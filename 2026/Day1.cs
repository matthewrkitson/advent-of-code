using System;
using System.IO;
using System.Linq;

public class Day1
{
    public static void Solution()
    {
        var result = File.ReadAllLines("day1.txt")
            .Select(int.Parse)
            .GroupBy(x => x)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .Take(3)
            .Aggregate(1, (x, y) => x * y);

        Console.WriteLine($"Result: {result}");

        var result2 = File.ReadAllLines("day1.txt")
            .Select(int.Parse)
            .GroupBy(x => x)
            .OrderBy(g => g.Count())
            .Select(g => g.Key)
            .Take(3)
            .Aggregate(1, (x, y) => x * y);

        Console.WriteLine($"Result: {result2}");
    }
}