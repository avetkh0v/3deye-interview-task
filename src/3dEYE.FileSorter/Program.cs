using _3dEYE.FileSorter.Options;
using _3dEYE.FileSorter.Services;

namespace _3dEYE.FileSorter;

public static class Program
{
    public static int Main(string[] args)
    {
        if (!ValidateArgsCount(args))
        {
            return 1;
        }

        try
        {
            var options = new FileSorterOptions
            {
                InputPath = args[0],
                OutputPath = args[1]
            };

            var chunkBuilder = new ChunkBuilder(options);
            var fileSorter = new ExternalMergeSorter(chunkBuilder, options);

            fileSorter.Sort();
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
        if (args.Length == 2)
        {
            return true;
        }

        PrintUsage();
        return false;
    }

    private static void PrintUsage()
    {
        Console.Error.WriteLine("Usage: FileSorter <inputPath> <outputPath>");
        Console.Error.WriteLine("  <inputPath>    Source file path to sort");
        Console.Error.WriteLine("  <outputPath>   Target file output path");
    }
}