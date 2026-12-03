namespace WorkflowLabApp.Abstractions;

public interface IRepository<T> where T : class, IEntity
{
    void Add(T item);
    T? FindById(Guid id);
    IEnumerable<T> Find(Func<T, bool> predicate);
    IReadOnlyCollection<T> GetAll();
}
