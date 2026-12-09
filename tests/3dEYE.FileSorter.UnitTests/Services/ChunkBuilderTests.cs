using _3dEYE.FileSorter.Options;
using _3dEYE.FileSorter.Services;
using Xunit;

namespace _3dEYE.FileSorter.UnitTests.Services;

public class ChunkBuilderTests : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory();

    [Fact]
    public void When_InputContainsAnInvalidLineAndAPartialChunk_Then_OnlyValidRecordsAreWrittenInSortedChunks()
    {
        // Arrange
        var inputPath = Path.Combine(_directory.FullName, "input.txt");
        File.WriteAllLines(inputPath, ["3. Apple", "invalid", "1. Apple", "2. Banana"]);
        var builder = new ChunkBuilder(new FileSorterOptions
        {
            MaxLinesPerChunk = 2,
            MaxDegreeOfParallelism = 1,
            IoBufferSize = 4096
        });

        // Act
        var count = builder.BuildChunks(inputPath, _directory.FullName);

        // Assert
        Assert.Equal(2, count);

        var chunk1 = File.ReadAllLines(Path.Combine(_directory.FullName, "chunk-0-0.txt"));
        Assert.Equal(new[] { "1. Apple", "3. Apple" }, chunk1);

        var chunk2 = File.ReadAllLines(Path.Combine(_directory.FullName, "chunk-0-1.txt"));
        Assert.Single(chunk2);
        Assert.Equal("2. Banana", chunk2[0]);
    }

    public void Dispose()
    {
        _directory.Delete(recursive: true);
        GC.SuppressFinalize(this);
    }
}
