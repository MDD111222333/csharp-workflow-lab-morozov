using WorkflowLabApp.Domain;
using WorkflowLabApp.Extensions;
namespace WorkflowLabApp.Services;

public sealed class ReportService
{
    private readonly IEnumerable<Transaction> _transactions;
    public ReportService(IEnumerable<Transaction> transactions) =>
        _transactions = transactions ?? throw new ArgumentNullException(nameof(transactions));

    public IReadOnlyList<Transaction> GetTransactions(DateTime from, DateTime to) =>
        _transactions.GetTransactionsByPeriod(from, to).OrderBy(t => t.Date).ToList();

    public IReadOnlyList<CategoryTotal> GroupByCategory(DateTime from, DateTime to, string currency) =>
        _transactions.GetTransactionsByPeriod(from, to)
            .Where(t => t.Type == TransactionType.Expense && t.Money.Currency == currency.ToUpperInvariant())
            .GroupBy(t => t.Category)
            .Select(g => new CategoryTotal(g.Key, g.Sum(t => t.Money.Amount), currency.ToUpperInvariant()))
            .OrderByDescending(x => x.Amount).ToList();

    public IReadOnlyList<FinancialSummary> GetSummary(DateTime from, DateTime to) =>
        _transactions.GetTransactionsByPeriod(from, to)
            .GroupBy(t => t.Money.Currency)
            .Select(g => new FinancialSummary(g.Key,
                g.Where(t => t.Type == TransactionType.Income).Sum(t => t.Money.Amount),
                g.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Money.Amount)))
            .OrderBy(x => x.Currency).ToList();

    public decimal GetIncome(DateTime from, DateTime to, string currency) =>
        _transactions.GetTransactionsByPeriod(from, to)
            .Where(t => t.Type == TransactionType.Income && t.Money.Currency == currency.ToUpperInvariant())
            .Sum(t => t.Money.Amount);

    public decimal GetExpenses(DateTime from, DateTime to, string currency) =>
        _transactions.GetTransactionsByPeriod(from, to)
            .Where(t => t.Type == TransactionType.Expense && t.Money.Currency == currency.ToUpperInvariant())
            .Sum(t => t.Money.Amount);
}

public sealed record CategoryTotal(Category Category, decimal Amount, string Currency);
public sealed record FinancialSummary(string Currency, decimal Income, decimal Expenses)
{
    public decimal Balance => Income - Expenses;
}
