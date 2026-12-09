using _3dEYE.Common.Models;
using _3dEYE.TestFileGenerator.Services;
using Xunit;

namespace _3dEYE.TestFileGenerator.UnitTests.Services;

public class FileGeneratorTests : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory();

    [Fact]
    public void When_FileIsGenerated_Then_AllLinesCanBeParsed()
    {
        // Arrange
        var outputPath = Path.Combine(_directory.FullName, "input.txt");

        var entryGenerator = EntryGenerator.Create(42);
        var fileGenerator = new FileGenerator(entryGenerator);
        
        // Act
        fileGenerator.Generate(outputPath, 1_024);

        // Assert
        var lines = File.ReadAllLines(outputPath);
        Assert.NotEmpty(lines);
        Assert.All(lines, line => Assert.True(Entry.TryParse(line, out _)));
    }

    [Fact]
    public void When_OutputPathIsNull_Then_GenerationFails()
    {
        // Arrange
        var generator = new FileGenerator(EntryGenerator.Create(42));

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => generator.Generate(null, 1024));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void When_OutputPathIsEmptyOrWhiteSpace_Then_GenerationFails(string outputPath)
    {
        // Arrange
        var generator = new FileGenerator(EntryGenerator.Create(42));

        // Act & Assert
        Assert.Throws<ArgumentException>(() => generator.Generate(outputPath, 1024));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void When_TargetSizeIsNotPositive_Then_GenerationFails(long targetBytes)
    {
        // Arrange
        var generator = new FileGenerator(EntryGenerator.Create(42));

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => generator.Generate("fake", targetBytes));
    }

    public void Dispose()
    {
        _directory.Delete(recursive: true);
        GC.SuppressFinalize(this);
    }
}