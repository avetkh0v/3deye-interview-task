using System.Text;
using _3dEYE.FileSorter.Models;

namespace _3dEYE.FileSorter.Services;

public class ChunkReader(string path, int ioBufferSize) : IDisposable
{
    private readonly StreamReader _reader = new(path,
        Encoding.UTF8,
        detectEncodingFromByteOrderMarks: false,
        bufferSize: ioBufferSize);

    public SortableEntry Current { get; private set; }

    public bool MoveNext()
    {
        while (_reader.ReadLine() is { } line)
        {
            if (!SortableEntry.TryParse(line, out var entry))
            {
                continue;
            }

            Current = entry;
            return true;
        }

        return false;
    }

    public void Dispose()
    {
        _reader.Dispose();
        GC.SuppressFinalize(this);
    }
}
