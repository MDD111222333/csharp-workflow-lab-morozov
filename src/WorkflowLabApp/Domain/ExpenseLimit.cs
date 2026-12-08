using WorkflowLabApp.Exceptions;
namespace WorkflowLabApp.Domain;

public sealed record ExpenseLimit
{
    public Category Category { get; init; }
    public string Currency { get; init; }
    public decimal Amount { get; init; }

    public ExpenseLimit(Category category, string currency, decimal amount)
    {
        if (amount <= 0) throw new InvalidMoneyException("Лимит должен быть больше нуля.");
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        Category = category;
        Currency = currency.Trim().ToUpperInvariant();

        if (Currency.Length is < 3 or > 5)
            throw new InvalidMoneyException("Код валюты должен содержать от 3 до 5 символов.");

        Amount = decimal.Round(amount, 2, MidpointRounding.ToEven);

        if (Amount <= 0)
            throw new InvalidMoneyException("Лимит после округления должен быть больше нуля.");
    }
}
