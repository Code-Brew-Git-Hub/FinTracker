using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.Import;
using FinTracker.Domain.DTOs.Transactions;
using FinTracker.Domain.Enums;
using FinTracker.Domain.Models;
using FinTracker.Parser;
using Microsoft.Extensions.Caching.Memory;

namespace FinTracker.Application.Services;

public class ImportService(
    TransactionParser parser,
    IImportPresetService importPresetService,
    ITransactionRepository transactionRepository,
    ICategoryRepository categoryRepository,
    IMemoryCache memoryCache) : IImportService
{
    private const int TransactionSaveBatchSize = 100;
    private const int CategoryResolveBatchSize = 100;

    private static readonly MemoryCacheEntryOptions cacheEntryOptions = new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromHours(1))
        .SetPriority(CacheItemPriority.Normal);

    public async Task<CsvPreviewDto> PreviewAsync(StreamReader reader, string filename)
    {
        var structure = await parser.ReadFileStructureAsync(reader, filename);
        var presets = await importPresetService.GetAllAsync();
        var match = await importPresetService.FindMatchAsync(structure.Headers);

        return new CsvPreviewDto
        {
            Headers = structure.Headers,
            DetectedDelimiter = match?.ParseOptions.Delimiter ?? structure.DetectedDelimiter,
            MatchedPresetId = match?.Id,
            MatchedPresetName = match?.Name,
            SuggestedParseOptions = match?.ParseOptions,
            Presets = presets.ToList()
        };
    }

    public Task<ImportResultDto> ImportAsync(StreamReader reader, string filename, Guid presetId, Guid userId) =>
        ImportCoreAsync(reader, filename, presetId, options: null, userId);

    public Task<ImportResultDto> ImportAsync(StreamReader reader, string filename, CsvParseOptionsDto options, Guid userId) =>
        ImportCoreAsync(reader, filename, presetId: null, options, userId);

    private async Task<ImportResultDto> ImportCoreAsync(
        StreamReader reader,
        string filename,
        Guid? presetId,
        CsvParseOptionsDto? options,
        Guid userId)
    {
        CsvParseOptionsDto parseOptionsDto;
        if (presetId.HasValue)
        {
            parseOptionsDto = await importPresetService.GetParseOptionsAsync(presetId.Value);
        }
        else if (options != null)
        {
            parseOptionsDto = options;
        }
        else
        {
            throw new ArgumentException("Укажите presetId или mapping");
        }

        var parseOptions = ImportParseOptionsMapper.ToParserOptions(parseOptionsDto);
        var parseResult = await parser.ParseAsync(reader, filename, parseOptions);

        if (!parseResult.Transactions.Any() && parseResult.Errors.Any())
            throw new ArgumentException(parseResult.Errors.First().Reason);

        var pendingCategoryNames = new HashSet<string>();

        var importedCount = 0;
        var incomeCount = 0;
        var expenseCount = 0;
        var categories = new Dictionary<string, int>();
        var savedTransactions = new List<TransactionPreviewDto>();
        var minDate = DateTime.MaxValue;
        var maxDate = DateTime.MinValue;

        foreach (var p in parseResult.Transactions)
        {
            importedCount++;

            if (p.Amount < 0)
                expenseCount++;
            else
                incomeCount++;

            if (p.Date < minDate)
                minDate = p.Date;
            if (p.Date > maxDate)
                maxDate = p.Date;

            var categoryName = p.CategoryName;
            if (categories.ContainsKey(categoryName))
                categories[categoryName]++;
            else
                categories[categoryName] = 1;

            var category = await ResolveCategoryAsync(categoryName, pendingCategoryNames, userId);

            var newTransaction = new Transaction
            {
                Id = Guid.NewGuid(),
                DateUtc = p.Date.ToUniversalTime(),
                Amount = p.Amount,
                Currency = p.Currency,
                Description = p.Description,
                Type = p.Amount < 0 ? TransactionType.Expense : TransactionType.Income,
                CategoryId = category.Id,
                UserId = userId,
                IsDeleted = false
            };

            await transactionRepository.AddAsync(newTransaction);

            if (importedCount % TransactionSaveBatchSize == 0)
            {
                await transactionRepository.SaveChangesAsync();
                transactionRepository.ClearChangeTracker();
            }

            if (savedTransactions.Count < 5)
                savedTransactions.Add(new TransactionPreviewDto
                {
                    Amount = newTransaction.Amount,
                    DateUtc = newTransaction.DateUtc,
                    Description = newTransaction.Description,
                    Category = categoryName
                });
        }

        await transactionRepository.SaveChangesAsync();

        return new ImportResultDto
        {
            Total = importedCount + parseResult.Errors.Count,
            Imported = importedCount,
            Errors = parseResult.Errors.Select(e => new ImportErrorDto
            {
                Row = e.Row,
                Reason = e.Reason
            }).ToList(),
            Categories = categories
                .Select(c => new CategoryImportStatDto { Name = c.Key, Count = c.Value })
                .OrderByDescending(c => c.Count)
                .ToList(),
            Period = importedCount > 0 ? new DateRangeDto()
            {
                From = minDate,
                To = maxDate
            } : null,
            IncomeCount = incomeCount,
            ExpenseCount = expenseCount,
            Preview = savedTransactions
        };
    }

    private static string CacheKey(Guid userId, string name) => $"{userId}:{name}";

    private async Task<Category> ResolveCategoryAsync(
        string name,
        HashSet<string> pendingCategoryNames,
        Guid userId)
    {
        var cacheKey = CacheKey(userId, name);
        if (memoryCache.TryGetValue(cacheKey, out Category? category) && category is not null)
            return category;

        pendingCategoryNames.Add(name);

        if (pendingCategoryNames.Count >= CategoryResolveBatchSize)
            await FlushPendingCategoriesAsync(pendingCategoryNames, userId);

        if (memoryCache.TryGetValue(cacheKey, out category) && category is not null)
            return category;

        await FlushPendingCategoriesAsync(pendingCategoryNames, userId);

        if (memoryCache.TryGetValue(cacheKey, out category) && category is not null)
            return category;

        throw new InvalidOperationException($"Category '{name}' was not resolved after flush.");
    }

    private async Task FlushPendingCategoriesAsync(HashSet<string> pendingCategoryNames, Guid userId)
    {
        if (pendingCategoryNames.Count == 0)
            return;

        var fromDb = await categoryRepository.GetByNamesAsync(pendingCategoryNames, userId);
        foreach (var existing in fromDb)
            memoryCache.Set(CacheKey(userId, existing.Name), existing, cacheEntryOptions);

        var hasNew = false;
        foreach (var name in pendingCategoryNames)
        {
            var cacheKey = CacheKey(userId, name);
            if (memoryCache.TryGetValue(cacheKey, out Category? cached) && cached is not null)
                continue;

            var category = new Category { Id = Guid.NewGuid(), Name = name, UserId = userId };
            await categoryRepository.AddAsync(category);
            memoryCache.Set(cacheKey, category, cacheEntryOptions);
            hasNew = true;
        }

        if (hasNew)
            await categoryRepository.SaveChangesAsync();

        pendingCategoryNames.Clear();
    }
}
