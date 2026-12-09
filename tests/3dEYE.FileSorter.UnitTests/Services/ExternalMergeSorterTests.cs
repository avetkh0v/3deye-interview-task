using _3dEYE.FileSorter.Options;
using _3dEYE.FileSorter.Services;
using Xunit;

namespace _3dEYE.FileSorter.UnitTests.Services;

public class ExternalMergeSorterTests : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory();

    [Fact]
    public void When_Sort_Then_OutputIsSortedByTextAndNumber()
    {
        // Arrange
        var options = new FileSorterOptions
        {
            InputPath = Path.Combine(_directory.FullName, "input.txt"),
            OutputPath = Path.Combine(_directory.FullName, "output.txt"),
            TempDirectory = Path.Combine(_directory.FullName, "scratch"),
            MaxLinesPerChunk = 2,
            MaxChunksPerMerge = 2,
            MaxDegreeOfParallelism = 4
        };
        File.WriteAllLines(options.InputPath,
        [
            "9. Cherry", "10. Apple",
            "11. Banana", "2. Apple",
            "3. Cherry", "1. Banana",
            "2. Apple", "8. Date",
            "4. Banana"
        ]);
        string[] expected =
        [
            "2. Apple", "2. Apple", "10. Apple",
            "1. Banana", "4. Banana", "11. Banana",
            "3. Cherry", "9. Cherry",
            "8. Date"
        ];

        var chunkBuilder = new ChunkBuilder(options);
        var sorter = new ExternalMergeSorter(chunkBuilder, options);

        // Act
        sorter.Sort();

        // Assert
        Assert.Equal(expected, File.ReadAllLines(options.OutputPath));
    }


    [Fact]
    public void When_InputFileDoesNotExist_Then_SortThrows()
    {
        // Arrange
        var options = new FileSorterOptions
        {
            InputPath = Path.Combine(_directory.FullName, ".", "missing.txt"),
            OutputPath = Path.Combine(_directory.FullName, "output", "sorted.txt"),
            TempDirectory = Path.Combine(_directory.FullName, "scratch")
        };

        var chunkBuilder = new ChunkBuilder(options);
        var sorter = new ExternalMergeSorter(chunkBuilder, options);

        // Act & Assert
        Assert.Throws<FileNotFoundException>(sorter.Sort);
    }

    [Fact]
    public void When_OutputFileAlreadyExists_Then_SortThrows()
    {
        // Arrange
        var options = new FileSorterOptions
        {
            InputPath = Path.Combine(_directory.FullName, "input.txt"),
            OutputPath = Path.Combine(_directory.FullName, "output.txt"),
            TempDirectory = Path.Combine(_directory.FullName, "scratch")
        };
        File.WriteAllText(options.InputPath, "1. Apple");
        File.WriteAllText(options.OutputPath, "1. Apple");

        var chunkBuilder = new ChunkBuilder(options);
        var sorter = new ExternalMergeSorter(chunkBuilder, options);

        // Act & Assert
        Assert.Throws<IOException>(sorter.Sort);
    }

    [Fact]
    public void When_OutputPathIsAFileSystemRoot_Then_SortThrowsBeforeCreatingTemporaryFiles()
    {
        // Arrange
        var options = new FileSorterOptions
        {
            InputPath = Path.Combine(_directory.FullName, "input.txt"),
            OutputPath = Path.GetPathRoot(_directory.FullName)!,
            TempDirectory = Path.Combine(_directory.FullName, "scratch")
        };
        File.WriteAllText(options.InputPath, "1. Apple");

        var chunkBuilder = new ChunkBuilder(options);
        var sorter = new ExternalMergeSorter(chunkBuilder, options);

        // Act & Assert
        Assert.Throws<IOException>(sorter.Sort);
    }

    public void Dispose()
    {
        _directory.Delete(recursive: true);
        GC.SuppressFinalize(this);
    }
}