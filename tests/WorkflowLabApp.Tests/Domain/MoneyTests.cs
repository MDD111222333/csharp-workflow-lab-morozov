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
}
