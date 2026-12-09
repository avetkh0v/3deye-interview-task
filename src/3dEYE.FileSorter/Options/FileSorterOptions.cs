namespace _3dEYE.FileSorter.Options;

public record FileSorterOptions
{
    public string InputPath { get; init; } = string.Empty;
    public string OutputPath { get; init; } = string.Empty;
    public string TempDirectory { get; init; } = Path.GetTempPath();
    public int MaxLinesPerChunk { get; init; } = 2_000_000;
    public int MaxChunksPerMerge { get; init; } = 64;
    public int IoBufferSize { get; init; } = 128 * 1024;
    public int MaxDegreeOfParallelism { get; init; } = Environment.ProcessorCount;

    public void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(InputPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(OutputPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(TempDirectory);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaxLinesPerChunk);
        ArgumentOutOfRangeException.ThrowIfLessThan(MaxChunksPerMerge, 2);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(IoBufferSize);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaxDegreeOfParallelism);
    }
}