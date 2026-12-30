using FinTracker.Domain.DTOs.Transactions;

namespace FinTracker.Domain.DTOs.TransactionLinks;

public class TransactionLinkDto
{
    public Guid Id { get; set; }
    public string Type { get; set; }
    public List<TransactionDto> Transactions { get; set; }
}
