using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Vector = (int x, int y);
using Navigator = System.Func<(int x, int y)>;
using System.Text.RegularExpressions;

public class Day7
{
    public static void Solution()
    {
        var map = new Dictionary<string, Navigator>();
        var instructions = File.ReadAllLines("day7.txt")
            .Aggregate(map, Embed);
        
        var location = instructions["SHOVEL"]();
        Console.WriteLine("=== Day 7 ===");
        Console.WriteLine($"Location of SHOVEL is {location.x}, {location.y}");
    }

    private static readonly Regex positionPattern = new(@"(\w+) is at (\d+),(\d+)");
    private static readonly Regex relativePositionPattern = new(@"(\w+) is ([+-]\d+),([+-]\d+) from (\w+)");
    private static readonly Regex betweenPattern = new(@"(\w+) is between (\w+) and (\w+)");

    private static Dictionary<string, Navigator> Embed(Dictionary<string, Navigator> map, string line)
    {
        var position = positionPattern.Match(line);
        if (position.Success)
        {
            var name = position.Groups[1].Value;
            var x = int.Parse(position.Groups[2].Value);
            var y = int.Parse(position.Groups[3].Value);
            map[name] = () => (x, y);
            return map;
        }

        var relativePosition = relativePositionPattern.Match(line);
        if (relativePosition.Success)
        {
            var name = relativePosition.Groups[1].Value;
            var dx = int.Parse(relativePosition.Groups[2].Value);
            var dy = int.Parse(relativePosition.Groups[3].Value);
            var from = relativePosition.Groups[4].Value;
            map[name] = () => VAdd(map[from](), (dx, dy));
            return map;
        }

        var between = betweenPattern.Match(line);
        if (between.Success)
        {
            var name = between.Groups[1].Value;
            var a = between.Groups[2].Value;
            var b = between.Groups[3].Value;
            map[name] = () => VBetween(map[a](), map[b]());
            return map;
        }

        throw new InvalidOperationException($"Unable to match {line}");
    }

    private static Vector VAdd(Vector a, Vector b) => (a.x + b.x, a.y + b.y);

    private static Vector VBetween(Vector a, Vector b) => ((a.x + b.x) / 2, (a.y + b.y) / 2);

    private static Vector VEcho(Vector a) 
    {
        Console.WriteLine($"{a.x}, {a.y}");
        return a;
    }
}