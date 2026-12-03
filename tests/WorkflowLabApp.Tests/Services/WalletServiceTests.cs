using WorkflowLabApp.Domain;
using WorkflowLabApp.Repositories;
using WorkflowLabApp.Services;
namespace WorkflowLabApp.Tests.Services;

public class WalletServiceTests
{
    [Fact]
    public void AddExpense_ExceedsLimit_RaisesEvent()
    {
        var service = new WalletService(new InMemoryRepository<Transaction>());
        service.SetLimit(new ExpenseLimit(Category.Food, "RUB", 100m));
        ExpenseLimitExceededEventArgs? received = null;
        service.ExpenseLimitExceeded += (_, args) => received = args;
        service.AddTransaction(120m, "RUB", TransactionType.Expense, Category.Food, DateTime.Today);
        Assert.NotNull(received);
        Assert.Equal(120m, received.ActualAmount.Amount);
    }

    [Fact]
    public void SetLimit_StoresLimit()
    {
        var service = new WalletService(new InMemoryRepository<Transaction>());
        service.SetLimit(new ExpenseLimit(Category.Transport, "RUB", 500m));
        Assert.Single(service.GetLimits());
    }
}
