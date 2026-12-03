namespace WorkflowLabApp.Exceptions;
public sealed class InvalidMoneyException : WalletException
{
    public InvalidMoneyException(string message) : base(message) { }
}
