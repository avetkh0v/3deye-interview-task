using System.Globalization;

namespace _3dEYE.Common.Models;

public readonly record struct Entry(long Number, string Text)
{
    private const string Separator = ". ";

    public static bool TryParse(ReadOnlySpan<char> line, out Entry entry)
    {
        entry = default;

        if (!TryParse(line, out var number, out var textStart))
        {
            return false;
        }

        entry = new Entry(number, line[textStart..].ToString());
        return true;
    }

    public static bool TryParse(ReadOnlySpan<char> line, out long number, out int textStart)
    {
        number = 0;
        textStart = 0;

        var separatorIndex = line.IndexOf(Separator.AsSpan(), StringComparison.Ordinal);
        if (separatorIndex <= 0)
        {
            return false;
        }

        var start = separatorIndex + Separator.Length;
        if (start == line.Length)
        {
            return false;
        }

        var numberSpan = line[..separatorIndex];
        if (!long.TryParse(numberSpan, NumberStyles.Integer, CultureInfo.InvariantCulture, out number))
        {
            return false;
        }

        textStart = start;
        return true;
    }

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Number}{Separator}{Text}");
}