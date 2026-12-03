using WorkflowLabApp.Domain;
namespace WorkflowLabApp.Storage;
public sealed record WalletData(IReadOnlyList<Transaction> Transactions, IReadOnlyList<ExpenseLimit> Limits);
