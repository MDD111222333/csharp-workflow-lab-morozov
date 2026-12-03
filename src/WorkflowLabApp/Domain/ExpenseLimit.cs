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
        Amount = decimal.Round(amount, 2, MidpointRounding.ToEven);
    }
}
