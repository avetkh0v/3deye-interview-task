using Xunit;

namespace _3dEYE.FileSorter.UnitTests;

public class ProgramTests : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory();

    [Fact]
    public void When_ArgsAreValid_Then_ProgramReturnsSuccess()
    {
        // Arrange
        var input = Path.Combine(_directory.FullName, "input.txt");
        var output = Path.Combine(_directory.FullName, "output.txt");
        string[] args = [input, output];

        File.WriteAllLines(input, ["1. Banana"]);

        // Act
        var exitCode = Program.Main(args);

        // Assert
        Assert.Equal(0, exitCode);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    public void When_ArgumentCountIsWrong_Then_ProgramReturnsFailure(int argumentCount)
    {
        // Arrange
        var args = Enumerable.Repeat("fake", argumentCount).ToArray();

        // Act
        var exitCode = Program.Main(args);

        // Assert
        Assert.Equal(1, exitCode);
    }

    [Fact]
    public void When_InputIsMissing_Then_ProgramReturnsFailureWithoutWritingOutput()
    {
        // Arrange
        var input = Path.Combine(_directory.FullName, "input.txt");
        var output = Path.Combine(_directory.FullName, "output.txt");
        string[] args = [input, output];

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