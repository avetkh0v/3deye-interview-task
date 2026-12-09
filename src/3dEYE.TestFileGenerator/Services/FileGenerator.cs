using System.Text;

namespace _3dEYE.TestFileGenerator.Services;

public class FileGenerator
{
    private readonly EntryGenerator _entryGenerator;

    private  readonly UTF8Encoding _utf8NoBom = new(false);
    private const int WriterBufferSizeChars = 128 * 1024;

    public FileGenerator(EntryGenerator entryGenerator)
    {
        _entryGenerator = entryGenerator ?? throw new ArgumentNullException(nameof(entryGenerator));
    }

    public void Generate(string outputPath, long targetBytes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(targetBytes);

        var path = GetFullPath(outputPath);
        using var stream = new FileStream(path,
            FileMode.Create, FileAccess.Write, FileShare.None,
            bufferSize: 0);
        using var writer = new StreamWriter(stream,
            _utf8NoBom,
            WriterBufferSizeChars,
            leaveOpen: true);
        writer.NewLine = "\n";

        var remainingBytes = targetBytes;
        while (remainingBytes > 0)
        {
            var line = _entryGenerator.NextLine();
            writer.WriteLine(line);
            remainingBytes -= _utf8NoBom.GetByteCount(line) + 1L;
        }
    }

    private static string GetFullPath(string outputPath)
    {
        var path = Path.GetFullPath(outputPath);
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        return path;
    }
}