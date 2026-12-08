using WorkflowLabApp.Domain;

namespace WorkflowLabApp.Tests.Domain;

public class ExpenseLimitTests
{
    [Fact]
    public void Constructor_ValidValues_CreatesLimit()
    {
        var limit = new ExpenseLimit(Category.Food, "rub", 100.25m);

        Assert.Equal(Category.Food, limit.Category);
        Assert.Equal("RUB", limit.Currency);
        Assert.Equal(100.25m, limit.Amount);
    }
}
