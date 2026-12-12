using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public class Day5
{
    public static void Solution()
    {
        Solution_Part1();
        Solution_Part2();
    }

    public static void Solution_Part1()
    {
        var nop = "[nop]";
        var input = "[oct] [bksp] [0->2] [*7] [9] [/2] [8] [1->9] [*5]";
        var buttons = $"{input} {nop}".Split();

        var results = new HashSet<int>();
        var results2 = new Dictionary<int, List<IList<string>>>();
        var combinations = Combinations(buttons);
        foreach (var combination in combinations)
        {
            var result = Evaluate(combination);
            results.Add(result);
            if (!results2.ContainsKey(result)) { results2[result] = new List<IList<string>>(); }
            results2[result].Add(combination);
        }

        Console.WriteLine("=== Day 5 ===");
        Console.WriteLine($"Possible outputs: {results.Count}");
        foreach (var result in results2.Keys.OrderBy(x => x))
        {
            Console.WriteLine($"{result,4}: {PP(results2[result])}");
        }
        Console.WriteLine($"Sum of possible outputs: {results.Sum()}");
    }

    public static IEnumerable<IList<string>> Combinations(string[] buttons)
    {
        foreach (var button1 in buttons)
            foreach (var button2 in buttons)
                foreach (var button3 in buttons)
                    yield return new[] { button1, button2, button3};
    }

    public static string P(IEnumerable<string> items)
    {
        return string.Join(" ", items);
    }

    public static string PP(List<IList<string>> itemss)
    {
        return string.Join(", ", itemss.Select(P));
    }

    public static int Evaluate(IEnumerable<string> buttons)
    {
        // nop, oct, bksp, x->y, *x, x, /x
        var regex = new Regex(@"\[(?<nop>nop)|(?<oct>oct)|(?<bksp>bksp)|(?<mapx>\d)->(?<mapy>\d)|\*(?<multiply>\d)|/(?<divide>\d)|(?<number>\d)\]");
        var result = 0;
        foreach (var button in buttons)
        {
            var match = regex.Match(button);
            if (match.Groups["nop"].Success)
            {
                // Nop - do nothing
            }
            else if (match.Groups["oct"].Success)
            {
                result = Convert.ToInt32(Convert.ToString(result, 8));
            }
            else if (match.Groups["bksp"].Success)
            {
                result /= 10;
            }
            else if (match.Groups["mapx"].Success && match.Groups["mapy"].Success)
            {
                var x = match.Groups["mapx"].Value;
                var y = match.Groups["mapy"].Value;
                result = Convert.ToInt32(result.ToString().Replace(x, y));
            }
            else if (match.Groups["multiply"].Success)
            {
                result *= Convert.ToInt32(match.Groups["multiply"].Value);
            }
            else if (match.Groups["divide"].Success)
            {
                result /= Convert.ToInt32(match.Groups["divide"].Value);
            }
            else if (match.Groups["number"].Success)
            {
                result = result * 10 + Convert.ToInt32(match.Groups["number"].Value);
            }
            else
            {
                throw new InvalidOperationException($"Could not convert {button} to a valid operation.");
            }
        }

        return result;
    }

    private static void Solution_Part2()
    {
        var input = "[oct] [bksp] [0->2] [*7] [9] [/2] [8] [1->9] [*5]";
        var buttons = input.Split();

        var results = new Dictionary<int, string[]>();
        var queue = new Queue<string[]>(buttons.Select(b => new[] { b }));

        while (queue.Count > 0)
        {
            var combination = queue.Dequeue();
            var result = Evaluate(combination);
            if (result > 9999 || results.ContainsKey(result))
            {
                continue;
            }

            results.Add(result, combination);
            foreach (var button in buttons)
            {
                queue.Enqueue([.. combination, button]);
            }
        }

        Console.WriteLine($"Possible outputs with any number of presses: {results.Count}");
        foreach (var result in results.Keys.OrderBy(x => x))
        {
            Console.WriteLine($"{result,4}: {P(results[result])}");
        }
        Console.WriteLine($"Sum of possible outputs: {results.Keys.Sum()}");
    }
}