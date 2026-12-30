namespace FinTracker.Application.Abstractions.Infrastructure;

public interface IPasswordHasher
{
    string GenerateHash(string password);
    bool VerifyHash(string password, string hashedPassword);
}