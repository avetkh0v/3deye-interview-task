using System.Text;
using _3dEYE.FileSorter.Models;

namespace _3dEYE.FileSorter.Services;

public static class KWayMerger
{
    private static readonly UTF8Encoding Utf8NoBom = new(false);

    public static void Merge(IReadOnlyList<string> chunkPaths, string outputPath, int ioBufferSize)
    {
        var readers = new List<ChunkReader>(chunkPaths.Count);
        var queue = new PriorityQueue<ChunkReader, SortableEntry>(chunkPaths.Count, SortableEntry.Comparer);

        try
        {
            InitializeQueue(chunkPaths, readers, queue, ioBufferSize);

            using var stream = new FileStream(outputPath,
                FileMode.CreateNew, FileAccess.Write, FileShare.None,
                bufferSize: 0,
                FileOptions.None);
            using var writer = new StreamWriter(stream,
                Utf8NoBom,
                ioBufferSize,
                leaveOpen: true);

            WriteEntries(writer, queue);
        }
        finally
        {
            foreach (var reader in readers)
            {
                reader.Dispose();
            }
        }
    }

    private static void InitializeQueue(IReadOnlyList<string> chunkPaths, List<ChunkReader> readers,
        PriorityQueue<ChunkReader, SortableEntry> queue, int ioBufferSize)
    {
        foreach (var chunkPath in chunkPaths)
        {
            var reader = new ChunkReader(chunkPath, ioBufferSize);
            readers.Add(reader);

            EnqueueNext(queue, reader);
        }
    }

    private static void WriteEntries(StreamWriter writer, PriorityQueue<ChunkReader, SortableEntry> queue)
    {
        while (queue.TryDequeue(out var reader, out var entry))
        {
            EntryWriter.WriteLine(writer, entry);
            EnqueueNext(queue, reader);
        }
    }

    private static void EnqueueNext(PriorityQueue<ChunkReader, SortableEntry> queue, ChunkReader reader)
    {
        if (reader.MoveNext())
        {
            queue.Enqueue(reader, reader.Current);
        }
    }
}
