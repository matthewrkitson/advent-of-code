using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Vector = (int x, int y);
using Matrix = (int a, int b, int c, int d);

public class Day6
{
    public static void Solution()
    {
        var lines = File.ReadAllLines("day6.txt");

        var connections = GetConnections(lines);
        var size = (int)Math.Sqrt(connections.Count);
        var grid = new int[size, size];
        PopulateTopRow(grid, size, connections);
        FillDown(grid, size, connections);
        var centre = FindCentre(grid, size);

        Console.WriteLine("=== Day 6 ===");
        Console.WriteLine($"Result: {centre}");

        var (a, b, c) = FindLights(grid, size, 1, 2, 3);
        var (A, B, C) = GetDesiredPositions();
        var T = FindTransform(a, b, c, A, B, C);
        var t = FindDisplacement(a, T, A);
        var (x, y) = FindTransformedCoordinates(2026, grid, size, T, t);
        Console.WriteLine($"2026 is located at ({x}, {y})");
    }

    private static (Vector, Vector, Vector) FindLights(int[,] grid, int size, int na, int nb, int nc)
    {
        var a = FindNumber(grid, size, na);
        var b = FindNumber(grid, size, nb);
        var c = FindNumber(grid, size, nc);

        return (a, b, c);
    }

    private static (Vector, Vector, Vector) GetDesiredPositions() => (
            (47, 30),
            (29, 59),
            (56, 35)
        );

    private static Matrix FindTransform(Vector a, Vector b, Vector c, Vector A, Vector B, Vector C)
    {
        IEnumerable<Matrix> Flips =     [ (1, 0, 0, 1), (1, 0, 0, -1) ];
        IEnumerable<Matrix> Rotations = [ (1, 0, 0, 1), (0, -1, 1, 0), (-1, 0, 0, -1), (0, 1, -1, 0) ];
        
        var (AB, AC) = FindRelativePositions(A, B, C);
        foreach (var flip in Flips)
        {
            foreach (var rotation in Rotations)
            {
                var T = MatrixMultiply(flip, rotation);
                var a1 = MatrixMultiply(T, a);
                var b1 = MatrixMultiply(T, b);
                var c1 = MatrixMultiply(T, c);

                var (ab, ac) = FindRelativePositions(a1, b1, c1);
                if (ab == AB && ac == AC)
                {
                    return T;
                }
            }
        }

        throw new InvalidOperationException("Could not find transform to map vectors to desired position.");
    }

    private static (Vector, Vector) FindRelativePositions(Vector a, Vector b, Vector c)
        => (VMinus(b, a), VMinus(c, a));

    private static Vector FindDisplacement(Vector a, Matrix T, Vector A) =>
        VMinus(A, MatrixMultiply(T, a));

    private static Vector FindTransformedCoordinates(int n, int[,] grid, int size, Matrix T, Vector t)
    {
        var v = FindNumber(grid, size, n);
        var v1 = MatrixMultiply(T, v);
        var v2 = VAdd(v1, t);
        return v2;
    }

    private static Vector VMinus(Vector a, Vector b) => (a.x - b.x, a.y - b.y);

    private static Vector VAdd(Vector a, Vector b) => (a.x + b.x, a.y + b.y);

    private static Matrix MatrixMultiply(Matrix A, Matrix B) => 
        ( A.a * B.a + A.b * B.c,   A.a * B.b + A.b * B.d,
          A.c * B.a + A.d * B.c,   A.c * B.b + A.d * B.d);
    private static Vector MatrixMultiply(Matrix M, Vector V) => 
        (M.a * V.x + M.b * V.y,
         M.c * V.x + M.d * V.y);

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

    private static (int x, int y) FindNumber(int[,] grid, int size, int number)
    {
        foreach (var y in Enumerable.Range(0, size))
            foreach (var x in Enumerable.Range(0, size))
            { 
                if (grid[y, x] == number) { return (x,  y); }
            }
        
        throw new InvalidOperationException($"Number {number} not found in grid.");
    }
}