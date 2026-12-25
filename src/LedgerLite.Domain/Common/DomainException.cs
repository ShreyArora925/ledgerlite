namespace LedgerLite.Domain.Common;

/// <summary>Thrown when a business rule is broken (e.g. insufficient funds).</summary>
public class DomainException(string message) : Exception(message);
