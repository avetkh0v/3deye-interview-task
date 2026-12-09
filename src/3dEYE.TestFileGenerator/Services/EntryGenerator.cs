using _3dEYE.Common.Models;

namespace _3dEYE.TestFileGenerator.Services;

public class EntryGenerator
{
    private const long MinNumber = 1L;
    private const long MaxNumber = 10_000_000_000L;

    private static readonly string[] TextValues =
    [
        "Apple",
        "Apricot",
        "Avocado",
        "Banana",
        "Blueberry",
        "Broccoli",
        "Carrot",
        "Cherry",
        "Cucumber",
        "Garlic",
        "Grape",
        "Lemon",
        "Mango",
        "Onion",
        "Orange",
        "Peach",
        "Pear",
        "Pepper",
        "Potato",
        "Tomato"
    ];

    private readonly Random _random;

    private EntryGenerator(Random random)
    {
        _random = random;
    }

    public static EntryGenerator Create(int? seed = null)
    {
        var random = seed.HasValue ? new Random(seed.Value) : Random.Shared;

        return new EntryGenerator(random);
    }

    public string NextLine()
    {
        var text = TextValues[_random.Next(TextValues.Length)];
        var number = _random.NextInt64(MinNumber, MaxNumber);

        return new Entry(number, text).ToString();
    }
}