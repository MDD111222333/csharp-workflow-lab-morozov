using System.Text.Json;
using WorkflowLabApp.Domain;
namespace WorkflowLabApp.Storage;

public sealed class JsonWalletStorage : IDisposable
{
    private readonly FileStream _stream;
    private bool _disposed;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public JsonWalletStorage(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (directory is not null) Directory.CreateDirectory(directory);
        _stream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read);
    }

    public WalletData Load()
    {
        ThrowIfDisposed();
        if (_stream.Length == 0) return new WalletData([], []);
        try
        {
            _stream.Position = 0;
            var data = JsonSerializer.Deserialize<WalletData>(_stream, Options);
            return data ?? new WalletData([], []);
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("Файл кошелька содержит некорректные данные JSON.", ex);
        }
    }

    public void Save(IEnumerable<Transaction> transactions, IEnumerable<ExpenseLimit> limits)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(transactions);
        ArgumentNullException.ThrowIfNull(limits);
        var data = new WalletData(transactions.ToArray(), limits.ToArray());
        _stream.Position = 0;
        _stream.SetLength(0);
        JsonSerializer.Serialize(_stream, data, Options);
        _stream.Flush(true);
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);

    public void Dispose()
    {
        if (_disposed) return;
        _stream.Dispose();
        _disposed = true;
    }
}
