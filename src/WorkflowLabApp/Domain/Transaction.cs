using System.Text.Json.Serialization;
using WorkflowLabApp.Abstractions;
namespace WorkflowLabApp.Domain;

[method: JsonConstructor]
public sealed record Transaction(
    Guid Id,
    Money Money,
    TransactionType Type,
    Category Category,
    DateTime Date,
    string? Description) : IEntity
{
    public Transaction(Money money, TransactionType type, Category category, DateTime date, string? description = null)
        : this(Guid.NewGuid(), money, type, category, date, description?.Trim()) { }
}
