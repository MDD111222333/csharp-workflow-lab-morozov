namespace WorkflowLabApp.Storage;

public sealed class WalletJournal : IDisposable
{
    private readonly StreamWriter _writer;
    private bool _disposed;
    public WalletJournal(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (directory is not null) Directory.CreateDirectory(directory);
        _writer = new StreamWriter(new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Read));
    }
    public void Write(string message)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        _writer.WriteLine($"{DateTime.Now:O} | {message}");
        _writer.Flush();
    }
    public void Dispose()
    {
        if (_disposed) return;
        _writer.Dispose();
        _disposed = true;
    }
}
