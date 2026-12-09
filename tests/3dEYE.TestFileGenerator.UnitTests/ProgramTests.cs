using _3dEYE.TestFileGenerator.Services;
using Xunit;

namespace _3dEYE.TestFileGenerator.UnitTests;

public class ProgramTests : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory();

    [Fact]
    public void When_ArgsAreValid_Then_ProgramReturnsSuccess()
    {
        // Arrange
        const string seed = "42";
        var output = Path.Combine(_directory.FullName, "output.txt");
        var expected = Path.Combine(_directory.FullName, "expected.txt");

        string[] args = [output, "1KB", seed];

        var entryGenerator = EntryGenerator.Create(int.Parse(seed));
        var fileGenerator = new FileGenerator(entryGenerator);
        fileGenerator.Generate(expected, 1_024);

        // Act
        var exitCode = Program.Main(args);

        // Assert
        Assert.Equal(0, exitCode);
        Assert.Equal(File.ReadAllBytes(expected), File.ReadAllBytes(output));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(4)]
    public void When_ArgumentCountIsWrong_Then_ProgramReturnsFailure(int argumentCount)
    {
        // Arrange
        var args = Enumerable.Repeat("fake", argumentCount).ToArray();

        // Act
        var exitCode = Program.Main(args);

        // Assert
        Assert.Equal(1, exitCode);
    }

    [Theory]
    [InlineData("invalid", "42")]
    [InlineData("0", "42")]
    [InlineData("1KB", "invalid")]
    public void When_SizeOrSeedIsInvalid_Then_ProgramReturnsFailure(string size, string seed)
    {
        // Arrange
        string[] args = ["output.txt", size, seed];

        // Act
        var exitCode = Program.Main(args);

        // Assert
        Assert.Equal(1, exitCode);
    }

    [Fact]
    public void When_GenerationThrows_Then_ProgramReturnsFailure()
    {
        // Arrange
        string[] args = ["", "1KB", "42"];

        // Act
        var exitCode = Program.Main(args);

        // Assert
        Assert.Equal(1, exitCode);
    }

    public void Dispose()
    {
        _directory.Delete(recursive: true);
        GC.SuppressFinalize(this);
    }
}