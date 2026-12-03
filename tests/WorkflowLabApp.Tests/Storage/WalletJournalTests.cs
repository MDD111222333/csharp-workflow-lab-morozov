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
}
