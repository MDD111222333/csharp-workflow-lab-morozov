namespace WorkflowLabApp.Domain;

public sealed record ExpenseLimit
{
    public Category Category { get; init; }
    public string Currency { get; init; }
    public decimal Amount { get; init; }

    public ExpenseLimit(Category category, string currency, decimal amount)
    {
        var money = new Money(amount, currency);

        Category = category;
        Currency = money.Currency;
        Amount = money.Amount;
    }
}
