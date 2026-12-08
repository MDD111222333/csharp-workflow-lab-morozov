using WorkflowLabApp.Exceptions;
namespace WorkflowLabApp.Domain;

public readonly struct Money : IEquatable<Money>
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        if (amount <= 0) throw new InvalidMoneyException("Сумма должна быть больше нуля.");
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        Currency = currency.Trim().ToUpperInvariant();
        if (Currency.Length is < 3 or > 5) throw new InvalidMoneyException("Код валюты должен содержать от 3 до 5 символов.");
        Amount = decimal.Round(amount, 2, MidpointRounding.ToEven);
	if (Amount <= 0) throw new InvalidMoneyException("Сумма после округления должна быть больше нуля.");
    }

    private Money(decimal amount, string currency, bool allowZero)
    {
        if (amount < 0 || (!allowZero && amount == 0)) throw new InvalidMoneyException("Некорректная сумма.");
        Amount = decimal.Round(amount, 2, MidpointRounding.ToEven);
        Currency = currency;
    }

    public static Money Zero(string currency) => new(0, currency.Trim().ToUpperInvariant(), true);

    public static Money operator +(Money left, Money right)
    {
        EnsureSameCurrency(left, right);
        return new Money(left.Amount + right.Amount, left.Currency, true);
    }

    public static Money operator -(Money left, Money right)
    {
        EnsureSameCurrency(left, right);
        var result = left.Amount - right.Amount;
        if (result < 0) throw new InvalidMoneyException("Результат вычитания не может быть отрицательным.");
        return new Money(result, left.Currency, true);
    }

    private static void EnsureSameCurrency(Money left, Money right)
    {
        if (!string.Equals(left.Currency, right.Currency, StringComparison.OrdinalIgnoreCase))
            throw new CurrencyMismatchException(left.Currency, right.Currency);
    }

    public bool Equals(Money other) => Amount == other.Amount && Currency == other.Currency;
    public override bool Equals(object? obj) => obj is Money other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(Amount, Currency);
    public override string ToString() => $"{Amount:N2} {Currency}";
}
