using System.Globalization;
using _3dEYE.TestFileGenerator.Helpers;
using _3dEYE.TestFileGenerator.Services;

namespace _3dEYE.TestFileGenerator;

public static class Program
{
    public static int Main(string[] args)
    {
        if (!ValidateArgsCount(args))
        {
            return 1;
        }

        var path = args[0];

        if (!ByteSize.TryParse(args[1], out var targetBytes))
        {
            Console.Error.WriteLine($"Invalid size: {args[1]}.");
            PrintUsage();
            return 1;
        }

        int? seed = null;
        if (args.Length == 3)
        {
            if (!int.TryParse(args[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedSeed))
            {
                Console.Error.WriteLine($"Invalid seed: {args[2]}.");
                PrintUsage();
                return 1;
            }

            seed = parsedSeed;
        }

        try
        {
            var entryGenerator = EntryGenerator.Create(seed);
            var fileGenerator = new FileGenerator(entryGenerator);

            fileGenerator.Generate(path, targetBytes);

            Console.WriteLine($"Done: {Path.GetFullPath(path)}.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    private static bool ValidateArgsCount(string[] args)
    {
        if (args.Length is >= 2 and <= 3)
        {
            return true;
        }

        PrintUsage();
        return false;
    }

    private static void PrintUsage()
    {
        Console.Error.WriteLine("Usage: FileGenerator <path> <size> [seed]");
        Console.Error.WriteLine("  <path>         Target file output path");
        Console.Error.WriteLine("  <size>         Target size in bytes or with suffix: KB, MB, GB (e.g. 500MB, 2GB)");
        Console.Error.WriteLine("  [seed]         Optional integer seed for reproducible generation");
    }
}
