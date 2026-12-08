using WorkflowLabApp.Domain;
using WorkflowLabApp.Exceptions;

namespace WorkflowLabApp.Tests.Domain;

public class ExpenseLimitTests
{
    [Fact]
    public void Constructor_SmallAmountRoundedToZero_Throws()
        => Assert.Throws<InvalidMoneyException>(
            () => new ExpenseLimit(Category.Food, "RUB", 0.004m));

    [Theory]
    [InlineData("100.126", "100.13")]
    [InlineData("100.124", "100.12")]
    [InlineData("100.125", "100.12")]
    public void Constructor_RoundsAmountToTwoDecimalPlaces(
        string amount, string expected)
    {
        var limit = new ExpenseLimit(
            Category.Food,
            "RUB",
            decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture));

        var expectedAmount = decimal.Parse(
            expected, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(expectedAmount, limit.Amount);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_EmptyCurrency_Throws(string currency)
        => Assert.Throws<ArgumentException>(
            () => new ExpenseLimit(Category.Food, currency, 100m));

    [Theory]
    [InlineData("RU")]
    [InlineData("RUBLES")]
    public void Constructor_InvalidCurrencyLength_Throws(string currency)
        => Assert.Throws<InvalidMoneyException>(
            () => new ExpenseLimit(Category.Food, currency, 100m));
}