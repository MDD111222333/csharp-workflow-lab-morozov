using WorkflowLabApp.Domain;
using WorkflowLabApp.Repositories;
namespace WorkflowLabApp.Tests.Repositories;

public class RepositoryTests
{
    [Fact]
    public void Add_AndFindById_ReturnsSameEntity()
    {
        var repository = new InMemoryRepository<Transaction>();
        var item = new Transaction(new Money(20m, "RUB"), TransactionType.Income, Category.Salary, DateTime.Today);
        repository.Add(item);
        Assert.Same(item, repository.FindById(item.Id));
    }

    [Fact]
    public void Find_AppliesPredicate()
    {
        var repository = new InMemoryRepository<Transaction>();
        repository.Add(new Transaction(new Money(20m, "RUB"), TransactionType.Income, Category.Salary, DateTime.Today));
        repository.Add(new Transaction(new Money(5m, "RUB"), TransactionType.Expense, Category.Food, DateTime.Today));
        Assert.Single(repository.Find(t => t.Type == TransactionType.Expense));
    }

    [Fact]
    public void Add_DuplicateId_Throws()
    {
        var repository = new InMemoryRepository<Transaction>();
        var id = Guid.NewGuid();
        var first = new Transaction(id, new Money(20m, "RUB"), TransactionType.Income, Category.Salary, DateTime.Today, null);
        var second = first with { Description = "duplicate" };
        repository.Add(first);
        Assert.Throws<InvalidOperationException>(() => repository.Add(second));
    }

[Fact]
public void FindById_NonExistingId_ReturnsNull()
{
    var repository = new InMemoryRepository<Transaction>();

    var result = repository.FindById(Guid.NewGuid());

    Assert.Null(result);
}
}
