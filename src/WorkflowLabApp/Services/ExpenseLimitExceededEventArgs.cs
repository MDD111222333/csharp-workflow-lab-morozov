using WorkflowLabApp.Domain;
namespace WorkflowLabApp.Services;

public sealed class ExpenseLimitExceededEventArgs : EventArgs
{
    public Category Category { get; }
    public Money Limit { get; }
    public Money ActualAmount { get; }
    public ExpenseLimitExceededEventArgs(Category category, Money limit, Money actualAmount)
        => (Category, Limit, ActualAmount) = (category, limit, actualAmount);
}
