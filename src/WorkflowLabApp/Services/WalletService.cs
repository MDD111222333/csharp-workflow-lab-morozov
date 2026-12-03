using WorkflowLabApp.Abstractions;
using WorkflowLabApp.Domain;
namespace WorkflowLabApp.Services;

public sealed class WalletService
{
    private readonly IRepository<Transaction> _transactions;
    private readonly Dictionary<(Category Category, string Currency), ExpenseLimit> _limits = [];

    public event EventHandler<ExpenseLimitExceededEventArgs>? ExpenseLimitExceeded;

    public WalletService(IRepository<Transaction> transactions) =>
        _transactions = transactions ?? throw new ArgumentNullException(nameof(transactions));

    public Transaction AddTransaction(Money money, TransactionType type, Category category, DateTime date, string? description = null)
    {
        var transaction = new Transaction(money, type, category, date, description);
        _transactions.Add(transaction);
        CheckLimit(transaction);
        return transaction;
    }

    public Transaction AddTransaction(decimal amount, string currency, TransactionType type, Category category, DateTime date, string? description = null)
        => AddTransaction(new Money(amount, currency), type, category, date, description);

    public void SetLimit(ExpenseLimit limit)
    {
        ArgumentNullException.ThrowIfNull(limit);
        _limits[(limit.Category, limit.Currency)] = limit;
    }

    public IReadOnlyCollection<ExpenseLimit> GetLimits() => _limits.Values.ToArray();

    private void CheckLimit(Transaction transaction)
    {
        if (transaction.Type != TransactionType.Expense ||
            !_limits.TryGetValue((transaction.Category, transaction.Money.Currency), out var limit)) return;

        var total = _transactions.Find(t => t.Type == TransactionType.Expense &&
            t.Category == transaction.Category && t.Money.Currency == transaction.Money.Currency)
            .Sum(t => t.Money.Amount);
        if (total > limit.Amount)
        {
            var args = new ExpenseLimitExceededEventArgs(limit.Category,
                new Money(limit.Amount, limit.Currency), new Money(total, limit.Currency));
            ExpenseLimitExceeded?.Invoke(this, args);
        }
    }

    public IReadOnlyCollection<Transaction> GetAll() => _transactions.GetAll();
}
