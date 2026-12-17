using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

public class Day6
{
    public static void Solution()
    {
        var lines = File.ReadAllLines("day6.txt");

        // lines = [ 
        //         "7-8",
        //         "6-9,8",
        //         "1-4,6",
        //         "5-7,6,2",
        //         "9-2,4",
        //         "3-1",
        //         "8-3",
        // ];

        var connections = GetConnections(lines);
        var size = (int)Math.Sqrt(connections.Count);
        var grid = new int[size, size];
        PopulateTopRow(grid, size, connections);
        FillDown(grid, size, connections);
        var centre = FindCentre(grid, size);

        Console.WriteLine("=== Day 6 ===");
        Console.WriteLine($"Result: {centre}");
    }

    private static IDictionary<int, HashSet<int>> GetConnections(IEnumerable<string> lines)
    {
        IDictionary<int, HashSet<int>> connections = new Dictionary<int, HashSet<int>> ();
        return lines
            .Select(Parse)
            .SelectMany(Pairify)
            .Aggregate(connections, Enlist);

        (int, int[]) Parse(string line)
        {
            var parts = line.Split("-");
            var a = Convert.ToInt32(parts[0]);
            var b = parts[1].Split(",").Select(int.Parse).ToArray();
            return (a, b);
        }

        IEnumerable<(int, int)> Pairify((int, int[]) input)
        {
            var (a, bs) = input;
            return bs.SelectMany<int, (int, int)>(b => [ (a, b), (b, a) ]);
        }

        IDictionary<int, HashSet<int>> Enlist(IDictionary<int, HashSet<int>> connections, (int, int) pair)
        {
            var (a, b) = pair;
            if (!connections.TryGetValue(a, out HashSet<int> value)) { connections[a] = value = []; }
            value.Add(b);

            return connections;
        }
    }

    private static void PopulateTopRow(int[,] grid, int size, IDictionary<int, HashSet<int>> connections)
    {
        var corners = connections.Where(c => c.Value.Count == 2).ToArray();
        var edges = connections.Where(c => c.Value.Count == 3).ToArray();
        var cornersAndEdges = corners.Concat(edges).ToArray();

        var topRow = new List<KeyValuePair<int, HashSet<int>>> { corners.First() };
        do 
        {
            var lastInRow = topRow.Last();
            topRow.Add(cornersAndEdges.Where(c => c.Value.Contains(lastInRow.Key) && !topRow.Contains(c)).First());
        }
        while (!corners.Contains(topRow.Last()));

        foreach (var x in Enumerable.Range(0, size))
            { grid[0, x] = topRow[x].Key; }
    }

    private static void FillDown(int[,] grid, int size, IDictionary<int, HashSet<int>> connections)
    {
        foreach (int y in Enumerable.Range(1, size - 1))
        {
            foreach (int x in Enumerable.Range(0, size))
            {
                grid[y, x] = connections[grid[y - 1, x]].Except(KnownNeighbours(grid, x, y - 1)).Single();
            }
        }

        int[] KnownNeighbours(int[,] grid, int x, int y)
        {
            var knownNeighbours = new List<int>(3);
            if (y - 1 >= 0) { knownNeighbours.Add(grid[y - 1, x]); }
            if (x - 1 >= 0) { knownNeighbours.Add(grid[y, x - 1]); }
            if (x + 1 < size) { knownNeighbours.Add(grid[y, x + 1]); }
            return knownNeighbours.ToArray();
        }
    }

    private static int FindCentre(int[,] grid, int size)
    {
        return grid[size/2, size/2];
    }
}