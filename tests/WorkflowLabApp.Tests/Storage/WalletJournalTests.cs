using WorkflowLabApp.Storage;
namespace WorkflowLabApp.Tests.Storage;

public class WalletJournalTests
{
    [Fact]
    public void Write_AfterDispose_ThrowsObjectDisposedException()
    {
        var path = Path.Combine(Path.GetTempPath(), $"wallet-{Guid.NewGuid():N}.log");
        try
        {
            var journal = new WalletJournal(path);
            journal.Dispose();
            Assert.Throws<ObjectDisposedException>(() => journal.Write("test"));
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

[Fact]
public void Write_SavesMessageToFile()
{
    var path = Path.Combine(
        Path.GetTempPath(), $"wallet-{Guid.NewGuid():N}.log");

    try
    {
        using (var journal = new WalletJournal(path))
        {
            journal.Write("Тестовая операция");
        }

        var content = File.ReadAllText(path);

        Assert.Contains("Тестовая операция", content);
    }
    finally
    {
        if (File.Exists(path))
            File.Delete(path);
    }
}

[Theory]
[InlineData("")]
[InlineData("  ")]
public void Write_EmptyMessage_ThrowsArgumentException(string message)
{
    var path = Path.Combine(
        Path.GetTempPath(), $"wallet-{Guid.NewGuid():N}.log");

    try
    {
        using var journal = new WalletJournal(path);

        Assert.Throws<ArgumentException>(() => journal.Write(message));
    }
    finally
    {
        if (File.Exists(path))
            File.Delete(path);
    }
}
}
