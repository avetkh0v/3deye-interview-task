using BenchmarkDotNet.Running;

namespace _3dEYE.FileSorter.Benchmarks;

public static class Program
{
    public static void Main(string[] args)
    {
        BenchmarkRunner.Run<FileSorterBenchmarks>();
    }
}
