using System.Globalization;

namespace _3dEYE.TestFileGenerator.Helpers;

public static class ByteSize
{
    public static bool TryParse(string input, out long bytes)
    {
        bytes = 0;
        var text = input.Trim();

        var multiplier = text.Length < 2
            ? 1
            : text[^2..].ToUpperInvariant() switch
            {
                "KB" => 1024L,
                "MB" => 1024L * 1024,
                "GB" => 1024L * 1024 * 1024,
                _ => 1
            };

        if (multiplier != 1)
        {
            text = text[..^2].TrimEnd();
        }

        if (!long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value)
            || value <= 0
            || value > long.MaxValue / multiplier)
        {
            return false;
        }

        bytes = value * multiplier;
        return true;
    }
}
