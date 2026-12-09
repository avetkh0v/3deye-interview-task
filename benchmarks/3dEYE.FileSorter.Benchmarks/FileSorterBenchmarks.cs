using BenchmarkDotNet.Attributes;
using _3dEYE.FileSorter.Options;
using _3dEYE.FileSorter.Services;
using _3dEYE.TestFileGenerator.Services;

namespace _3dEYE.FileSorter.Benchmarks;

[MemoryDiagnoser]
public class FileSorterBenchmarks
{
    private ExternalMergeSorter? _sorter;
    private DirectoryInfo? _directory;
    private string? _outputPath;

    // [Params(50, 1024)]
    [Params(50, 100)]
    public int SizeMiB { get; set; }

    // [Params(1, 4)]
    [Params(1, 2)]
    public int Workers { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _directory = Directory.CreateTempSubdirectory("3deye-benchmark-");
        _outputPath = Path.Combine(_directory.FullName, "output.txt");
        var inputPath = Path.Combine(_directory.FullName, "input.txt");

        var entryGenerator = EntryGenerator.Create(seed: 42);
        var fileGenerator = new FileGenerator(entryGenerator);
        fileGenerator.Generate(inputPath, SizeMiB * 1_024 * 1_024);

        var options = new FileSorterOptions
        {
            InputPath = inputPath,
            OutputPath = _outputPath,
            TempDirectory = _directory.FullName,
            MaxDegreeOfParallelism = Workers
        };

        var chunkBuilder = new ChunkBuilder(options);
        _sorter = new ExternalMergeSorter(chunkBuilder, options);
    }

    [Benchmark]
    public void SortFile() => _sorter?.Sort();

    [IterationCleanup]
    public void DeleteOutput()
    {
        if (_outputPath is not null)
        {
            File.Delete(_outputPath);
        }
    }

    [GlobalCleanup]
    public void CleanUp() => _directory?.Delete(recursive: true);
}