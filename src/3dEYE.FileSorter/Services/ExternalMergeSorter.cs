using _3dEYE.FileSorter.Options;

namespace _3dEYE.FileSorter.Services;

public class ExternalMergeSorter(ChunkBuilder chunkBuilder, FileSorterOptions options)
{
    private readonly ChunkBuilder _chunkBuilder = chunkBuilder ?? throw new ArgumentNullException(nameof(chunkBuilder));
    private readonly FileSorterOptions _options = options ?? throw new ArgumentNullException(nameof(options));

    public void Sort()
    {
        _options.Validate();

        var fullInputPath = Path.GetFullPath(_options.InputPath);
        if (!File.Exists(fullInputPath))
        {
            throw new FileNotFoundException("Input file not found.", fullInputPath);
        }

        var fullOutputPath = Path.GetFullPath(_options.OutputPath);
        if (File.Exists(fullOutputPath))
        {
            throw new IOException($"Output file already exists: '{fullOutputPath}'.");
        }

        var outputDirectory = Path.GetDirectoryName(fullOutputPath);
        if (outputDirectory is null)
        {
            throw new IOException($"Cannot determine output directory for '{fullOutputPath}'.");
        }

        var tempDirectory = Path.Combine(_options.TempDirectory, $"3dEYE_{Guid.NewGuid()}");
        Directory.CreateDirectory(outputDirectory);
        Directory.CreateDirectory(tempDirectory);

        try
        {
            var chunkCount = _chunkBuilder.BuildChunks(fullInputPath, tempDirectory);

            var pass = 0;
            while (chunkCount > _options.MaxChunksPerMerge)
            {
                chunkCount = MergePass(tempDirectory, pass, chunkCount);
                pass++;
            }

            var chunkPaths = GetChunkPaths(tempDirectory, pass, chunkCount).ToArray();
            KWayMerger.Merge(chunkPaths, fullOutputPath, _options.IoBufferSize);
        }
        finally
        {
            TryDeleteDirectory(tempDirectory);
        }
    }

    private int MergePass(string directory, int pass, int chunkCount)
    {
        var groupCount = (chunkCount - 1) / _options.MaxChunksPerMerge + 1;

        var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = _options.MaxDegreeOfParallelism };
        Parallel.For(0, groupCount, parallelOptions, groupIndex =>
        {
            var chunkIndex = groupIndex * _options.MaxChunksPerMerge;
            var outputPath = ChunkBuilder.ChunkPath(directory, pass + 1, groupIndex);

            var groupSize = Math.Min(_options.MaxChunksPerMerge, chunkCount - chunkIndex);
            if (groupSize == 1)
            {
                File.Move(ChunkBuilder.ChunkPath(directory, pass, chunkIndex), outputPath);
                return;
            }

            var chunkPaths = Enumerable.Range(chunkIndex, groupSize)
                .Select(index => ChunkBuilder.ChunkPath(directory, pass, index))
                .ToArray();

            KWayMerger.Merge(chunkPaths, outputPath, _options.IoBufferSize);

            foreach (var chunkPath in chunkPaths)
            {
                File.Delete(chunkPath);
            }
        });

        return groupCount;
    }

    private static IEnumerable<string> GetChunkPaths(string directory, int pass, int chunkCount) =>
        Enumerable.Range(0, chunkCount).Select(index => ChunkBuilder.ChunkPath(directory, pass, index));

    private static void TryDeleteDirectory(string path)
    {
        try
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive: true);
            }
        }
        catch
        {
            // ignored
        }
    }
}