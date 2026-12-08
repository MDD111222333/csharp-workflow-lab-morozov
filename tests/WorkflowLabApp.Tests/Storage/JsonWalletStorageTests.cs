using WorkflowLabApp.Domain;
using WorkflowLabApp.Storage;
namespace WorkflowLabApp.Tests.Storage;

public class JsonWalletStorageTests
{
    [Fact]
    public void Save_AfterDispose_ThrowsObjectDisposedException()
    {
        var path = Path.Combine(Path.GetTempPath(), $"wallet-{Guid.NewGuid():N}.json");
        try
        {
            var storage = new JsonWalletStorage(path);
            storage.Dispose();
            Assert.Throws<ObjectDisposedException>(() => storage.Save([], []));
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [Fact]
    public void SaveAndLoad_RestoresTransactions()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"wallet-{Guid.NewGuid():N}");
        var path = Path.Combine(directory, "data.json");
        var transaction = new Transaction(new Money(125m, "RUB"), TransactionType.Expense,
            Category.Food, new DateTime(2026, 4, 5), "Продукты");
        try
        {
            using (var storage = new JsonWalletStorage(path))
                storage.Save([transaction], [new ExpenseLimit(Category.Food, "RUB", 1000m)]);
            using var loadedStorage = new JsonWalletStorage(path);
            var data = loadedStorage.Load();
            Assert.Single(data.Transactions);
            Assert.Equal(transaction.Id, data.Transactions[0].Id);
            Assert.Single(data.Limits);
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }

    [Fact]
    public void Dispose_CanBeCalledMoreThanOnce()
    {
        var path = Path.Combine(Path.GetTempPath(), $"wallet-{Guid.NewGuid():N}.json");
        try
        {
            var storage = new JsonWalletStorage(path);
            storage.Dispose();
            storage.Dispose();
            Assert.True(File.Exists(path));
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

[Fact]
public void Load_EmptyFile_ReturnsEmptyCollections()
{
    var path = Path.Combine(
        Path.GetTempPath(), $"wallet-{Guid.NewGuid():N}.json");

    try
    {
        using var storage = new JsonWalletStorage(path);

        var data = storage.Load();

        Assert.Empty(data.Transactions);
        Assert.Empty(data.Limits);
    }
    finally
    {
        if (File.Exists(path))
            File.Delete(path);
    }
}

[Fact]
public void Load_InvalidJson_ThrowsInvalidDataException()
{
    var path = Path.Combine(
        Path.GetTempPath(), $"wallet-{Guid.NewGuid():N}.json");

    try
    {
        File.WriteAllText(path, "{ invalid json }");

        using var storage = new JsonWalletStorage(path);

        Assert.Throws<InvalidDataException>(() => storage.Load());
    }
    finally
    {
        if (File.Exists(path))
            File.Delete(path);
    }
}

[Fact]
public void Load_AfterDispose_ThrowsObjectDisposedException()
{
    var path = Path.Combine(
        Path.GetTempPath(), $"wallet-{Guid.NewGuid():N}.json");

    try
    {
        var storage = new JsonWalletStorage(path);
        storage.Dispose();

        Assert.Throws<ObjectDisposedException>(() => storage.Load());
    }
    finally
    {
        if (File.Exists(path))
            File.Delete(path);
    }
}
}
