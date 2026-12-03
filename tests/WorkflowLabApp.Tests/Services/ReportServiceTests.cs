using WorkflowLabApp.Domain;
using WorkflowLabApp.Extensions;
using WorkflowLabApp.Services;
namespace WorkflowLabApp.Tests.Services;

public class ReportServiceTests
{
    private static Transaction Tx(decimal amount, TransactionType type, Category category, DateTime date) =>
        new(new Money(amount, "RUB"), type, category, date);

    [Fact]
    public void GetTransactionsByPeriod_IncludesPeriodBoundaries()
    {
        var from = new DateTime(2026, 1, 1);
        var to = new DateTime(2026, 1, 31);
        var service = new ReportService([Tx(1, TransactionType.Income, Category.Salary, from),
            Tx(2, TransactionType.Expense, Category.Food, to)]);
        Assert.Equal(2, service.GetTransactions(from, to).Count);
    }

    [Fact]
    public void GetTransactionsByPeriod_ReturnsMatchingTransactions()
    {
        var start = new DateTime(2026, 2, 1);
        var items = new[] { Tx(1, TransactionType.Income, Category.Salary, start.AddDays(-1)),
            Tx(2, TransactionType.Expense, Category.Food, start.AddDays(1)) };
        var result = items.GetTransactionsByPeriod(start, start.AddDays(2)).ToArray();
        Assert.Single(result);
        Assert.Equal(2m, result[0].Money.Amount);
    }

    [Fact]
    public void GroupByCategory_ReturnsCorrectTotals()
    {
        var date = new DateTime(2026, 3, 10);
        var service = new ReportService([Tx(10, TransactionType.Expense, Category.Food, date),
            Tx(15, TransactionType.Expense, Category.Food, date), Tx(7, TransactionType.Expense, Category.Transport, date)]);
        var result = service.GroupByCategory(date, date, "RUB");
        Assert.Equal(2, result.Count);
        Assert.Equal(25m, result.Single(x => x.Category == Category.Food).Amount);
    }

    [Fact]
    public void GetSummary_CalculatesIncomeExpensesAndBalance()
    {
        var date = DateTime.Today;
        var service = new ReportService([Tx(100, TransactionType.Income, Category.Salary, date),
            Tx(35, TransactionType.Expense, Category.Food, date)]);
        var summary = Assert.Single(service.GetSummary(date, date));
        Assert.Equal(100m, summary.Income);
        Assert.Equal(35m, summary.Expenses);
        Assert.Equal(65m, summary.Balance);
    }
}
