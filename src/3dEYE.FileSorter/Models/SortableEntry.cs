using _3dEYE.Common.Models;

namespace _3dEYE.FileSorter.Models;

public readonly record struct SortableEntry(string Line, long Number, int TextStart)
{
    public ReadOnlySpan<char> Text => Line.AsSpan(TextStart);

    public static IComparer<SortableEntry> Comparer { get; } =
        Comparer<SortableEntry>.Create(static (left, right) =>
        {
            var textComparison = left.Text.CompareTo(right.Text, StringComparison.Ordinal);
            return textComparison != 0 ? textComparison : left.Number.CompareTo(right.Number);
        });

    public static bool TryParse(string line, out SortableEntry entry)
    {
        entry = default;
        if (!Entry.TryParse(line, out var number, out var textStart))
        {
            return false;
        }

        entry = new SortableEntry(line, number, textStart);
        return true;
    }
}
