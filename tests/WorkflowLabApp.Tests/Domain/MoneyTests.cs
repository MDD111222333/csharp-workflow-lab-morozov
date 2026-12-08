using WorkflowLabApp.Domain;
using WorkflowLabApp.Exceptions;

namespace WorkflowLabApp.Tests.Domain;

public class MoneyTests
{
    [Fact]
    public void Add_SameCurrency_ReturnsSum()
    {
        var result = new Money(10m, "rub") + new Money(5m, "RUB");
        Assert.Equal(15m, result.Amount);
        Assert.Equal("RUB", result.Currency);
    }

    [Fact]
    public void Constructor_NegativeAmount_Throws()
        => Assert.Throws<InvalidMoneyException>(() => new Money(-1m, "RUB"));

    [Fact]
    public void Constructor_ZeroAmount_Throws()
        => Assert.Throws<InvalidMoneyException>(() => new Money(0m, "RUB"));

    [Fact]
    public void Add_DifferentCurrencies_Throws()
        => Assert.Throws<CurrencyMismatchException>(() => _ = new Money(10m, "RUB") + new Money(2m, "USD"));

    [Fact]
    public void Subtract_ProducesExpectedAmount()
    {
        var result = new Money(10m, "EUR") - new Money(3m, "EUR");
        Assert.Equal(7m, result.Amount);
    }

    [Fact]
    public void Subtract_ResultBelowZero_Throws()
        => Assert.Throws<InvalidMoneyException>(() => _ = new Money(2m, "EUR") - new Money(3m, "EUR"));

    [Fact]
    public void Constructor_SmallAmountRoundedToZero_Throws()
        => Assert.Throws<InvalidMoneyException>(() => new Money(0.004m, "RUB"));

    [Theory]
    [InlineData("10.126", "10.13")]
    [InlineData("10.124", "10.12")]
    [InlineData("10.125", "10.12")]
    public void Constructor_RoundsAmountToTwoDecimalPlaces(
        string amount, string expected)
    {
        var money = new Money(
            decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture),
            "RUB");

        var expectedAmount = decimal.Parse(
            expected, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(expectedAmount, money.Amount);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_EmptyCurrency_Throws(string currency)
        => Assert.Throws<ArgumentException>(() => new Money(10m, currency));

    [Theory]
    [InlineData("RU")]
    [InlineData("RUBLES")]
    public void Constructor_InvalidCurrencyLength_Throws(string currency)
        => Assert.Throws<InvalidMoneyException>(() => new Money(10m, currency));
}
