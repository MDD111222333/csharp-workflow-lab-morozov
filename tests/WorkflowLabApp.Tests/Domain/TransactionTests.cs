using WorkflowLabApp.Domain;
namespace WorkflowLabApp.Tests.Domain;

public class TransactionTests
{
    [Fact]
    public void Constructor_CreatesUniqueIdAndTrimsDescription()
    {
        var transaction = new Transaction(new Money(12m, "RUB"), TransactionType.Income,
            Category.Salary, DateTime.Today, "  Зарплата  ");
        Assert.NotEqual(Guid.Empty, transaction.Id);
        Assert.Equal("Зарплата", transaction.Description);
    }
}
