using WorkflowLabApp.Abstractions;
namespace WorkflowLabApp.Repositories;

public sealed class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly Dictionary<Guid, T> _items = [];
    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (!_items.TryAdd(item.Id, item)) throw new InvalidOperationException($"Объект с ID {item.Id} уже существует.");
    }
    public T? FindById(Guid id) => _items.GetValueOrDefault(id);
    public IEnumerable<T> Find(Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return _items.Values.Where(predicate);
    }
    public IReadOnlyCollection<T> GetAll() => _items.Values.ToArray();
}
