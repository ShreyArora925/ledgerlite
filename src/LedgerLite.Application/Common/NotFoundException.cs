namespace LedgerLite.Application.Common;

/// <summary>Thrown when a requested resource doesn't exist. Mapped to 404 on Web API day.</summary>
public sealed class NotFoundException(string message) : Exception(message);