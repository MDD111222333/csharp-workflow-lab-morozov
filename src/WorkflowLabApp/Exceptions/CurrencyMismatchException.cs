namespace WorkflowLabApp.Exceptions;
public sealed class CurrencyMismatchException : WalletException
{
    public CurrencyMismatchException(string left, string right)
        : base($"Нельзя выполнять операцию с разными валютами: {left} и {right}.") { }
}
