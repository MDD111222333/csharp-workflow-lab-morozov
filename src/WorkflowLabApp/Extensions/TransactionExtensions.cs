using WorkflowLabApp.Domain;
namespace WorkflowLabApp.Extensions;

public static class TransactionExtensions
{
    public static IEnumerable<Transaction> GetTransactionsByPeriod(
        this IEnumerable<Transaction> transactions, DateTime from, DateTime to)
    {
        ArgumentNullException.ThrowIfNull(transactions);
        if (from > to) throw new ArgumentException("Начало периода не может быть позже окончания.");
        foreach (var transaction in transactions)
            if (transaction.Date >= from && transaction.Date <= to)
                yield return transaction;
    }
}
