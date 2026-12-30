namespace FinTracker.Domain.Exceptions;

public class ConflictException(string message) : Exception(message);