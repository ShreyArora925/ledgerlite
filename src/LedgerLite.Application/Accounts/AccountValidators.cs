using FluentValidation;

namespace LedgerLite.Application.Accounts;

public class OpenAccountRequestValidator : AbstractValidator<OpenAccountRequest>
{
    public OpenAccountRequestValidator()
    {
        RuleFor(x => x.CustomerId).GreaterThan(0);

        RuleFor(x => x.AccountType)
            .Must(t => t?.ToUpperInvariant() is "CHEQUING" or "SAVINGS" or "CREDIT")
            .WithMessage("Account type must be CHEQUING, SAVINGS or CREDIT.");

        RuleFor(x => x.Currency)
            .Must(c => c?.ToUpperInvariant() is "CAD" or "USD")
            .WithMessage("Currency must be CAD or USD.");

        RuleFor(x => x.CreditLimit)
            .GreaterThan(0)
            .When(x => string.Equals(x.AccountType, "CREDIT", StringComparison.OrdinalIgnoreCase));
    }
}

public class MoneyRequestValidator : AbstractValidator<MoneyRequest>
{
    public MoneyRequestValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0);
    }

    // TODO 1: Amount must be greater than 0
}

public class TransferRequestValidator : AbstractValidator<TransferRequest>
{
    public TransferRequestValidator()
    {
        RuleFor(x => x.FromAccountId).GreaterThan(0);
        RuleFor(x => x.ToAccountId)
            .GreaterThan(0)
            .NotEqual(x => x.FromAccountId).WithMessage("Cannot transfer to the same account.");
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}