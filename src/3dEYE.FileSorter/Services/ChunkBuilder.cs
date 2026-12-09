using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using _3dEYE.FileSorter.Models;
using _3dEYE.FileSorter.Options;

namespace _3dEYE.FileSorter.Services;

public class ChunkBuilder(FileSorterOptions options)
{
    private readonly FileSorterOptions _options = options ?? throw new ArgumentNullException(nameof(options));

    private static readonly UTF8Encoding Utf8NoBom = new(false);
    private const int MaxInitialChunkCapacity = 262_144;

    public int BuildChunks(string inputPath, string outputPath)
    {
        var chunksCount = 0;

        var chunks = Partitioner.Create(ReadChunks(inputPath), EnumerablePartitionerOptions.NoBuffering);

        var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = _options.MaxDegreeOfParallelism };
        Parallel.ForEach(chunks, parallelOptions, chunk =>
        {
            chunk.Entries.Sort(SortableEntry.Comparer);

            var path = ChunkPath(outputPath, 0, chunk.Index);
            using var stream = new FileStream(path,
                FileMode.CreateNew, FileAccess.Write, FileShare.None,
                bufferSize: 0,
                FileOptions.None);
            using var writer = new StreamWriter(stream,
                Utf8NoBom,
                _options.IoBufferSize,
                leaveOpen: true);

            foreach (var entry in chunk.Entries)
            {
                EntryWriter.WriteLine(writer, entry);
            }

            Interlocked.Increment(ref chunksCount);
        });

        return chunksCount;
    }

    private IEnumerable<(int Index, List<SortableEntry> Entries)> ReadChunks(string path)
    {
        using var stream = new FileStream(path,
            FileMode.Open, FileAccess.Read, FileShare.Read,
            bufferSize: 0,
            FileOptions.SequentialScan);
        using var reader = new StreamReader(stream,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: false,
            bufferSize: _options.IoBufferSize,
            leaveOpen: true);

        List<SortableEntry>? entries = null;
        var capacity = Math.Min(_options.MaxLinesPerChunk, MaxInitialChunkCapacity);

        var index = 0;
        while (reader.ReadLine() is { } line)
        {
            if (!SortableEntry.TryParse(line, out var entry))
            {
                continue;
            }

            entries ??= new List<SortableEntry>(capacity);
            entries.Add(entry);

            if (entries.Count == _options.MaxLinesPerChunk)
            {
                yield return (index++, entries);
                entries = null;
            }
        }

        if (entries is { Count: > 0 })
        {
            yield return (index, entries);
        }
    }

    public static string ChunkPath(string directory, int pass, int chunkIndex) =>
        Path.Combine(directory, string.Create(CultureInfo.InvariantCulture, $"chunk-{pass}-{chunkIndex}.txt"));
}
