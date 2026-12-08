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

[Fact]
public void AddExpense_ExactlyAtLimit_DoesNotRaiseEvent()
{
    var service = new WalletService(new InMemoryRepository<Transaction>());
    service.SetLimit(new ExpenseLimit(Category.Food, "RUB", 100m));

    var eventRaised = false;
    service.ExpenseLimitExceeded += (_, _) => eventRaised = true;

    service.AddTransaction(100m, "RUB", TransactionType.Expense, Category.Food, DateTime.Today);

    Assert.False(eventRaised);
}

[Fact]
public void AddExpenses_TotalExceedsLimit_RaisesEvent()
{
    var service = new WalletService(new InMemoryRepository<Transaction>());
    service.SetLimit(new ExpenseLimit(Category.Food, "RUB", 100m));

    ExpenseLimitExceededEventArgs? received = null;
    service.ExpenseLimitExceeded += (_, args) => received = args;

    service.AddTransaction(60m, "RUB", TransactionType.Expense, Category.Food, DateTime.Today);
    service.AddTransaction(50m, "RUB", TransactionType.Expense, Category.Food, DateTime.Today);

    Assert.NotNull(received);
    Assert.Equal(110m, received.ActualAmount.Amount);
}

[Fact]
public void AddIncome_DoesNotRaiseExpenseLimitEvent()
{
    var service = new WalletService(new InMemoryRepository<Transaction>());
    service.SetLimit(new ExpenseLimit(Category.Food, "RUB", 100m));

    var eventRaised = false;
    service.ExpenseLimitExceeded += (_, _) => eventRaised = true;

    service.AddTransaction(150m, "RUB", TransactionType.Income, Category.Food, DateTime.Today);

    Assert.False(eventRaised);
}

[Fact]
public void AddExpense_DifferentCategory_DoesNotAffectLimit()
{
    var service = new WalletService(new InMemoryRepository<Transaction>());
    service.SetLimit(new ExpenseLimit(Category.Food, "RUB", 100m));

    var eventRaised = false;
    service.ExpenseLimitExceeded += (_, _) => eventRaised = true;

    service.AddTransaction(150m, "RUB", TransactionType.Expense, Category.Transport, DateTime.Today);

    Assert.False(eventRaised);
}

[Fact]
public void AddExpense_DifferentCurrency_DoesNotAffectLimit()
{
    var service = new WalletService(new InMemoryRepository<Transaction>());
    service.SetLimit(new ExpenseLimit(Category.Food, "RUB", 100m));

    var eventRaised = false;
    service.ExpenseLimitExceeded += (_, _) => eventRaised = true;

    service.AddTransaction(150m, "USD", TransactionType.Expense, Category.Food, DateTime.Today);

    Assert.False(eventRaised);
}
}
