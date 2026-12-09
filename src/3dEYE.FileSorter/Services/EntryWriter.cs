using System.Globalization;
using _3dEYE.FileSorter.Models;

namespace _3dEYE.FileSorter.Services;

public static class EntryWriter
{
    private const int MaxInt64Chars = 20;
    private static ReadOnlySpan<char> Separator => ". ";

    public static void WriteLine(StreamWriter writer, SortableEntry entry)
    {
        Span<char> numberBuffer = stackalloc char[MaxInt64Chars];

        if (!entry.Number.TryFormat(numberBuffer, out var charsWritten, provider: CultureInfo.InvariantCulture))
        {
            return;
        }

        writer.Write(numberBuffer[..charsWritten]);
        writer.Write(Separator);
        writer.WriteLine(entry.Text);
    }
}
