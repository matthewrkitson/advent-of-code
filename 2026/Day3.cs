using System;
using System.IO;
using System.Linq;

public class Day3
{
    public static void Solution()
    {
        var map = File.ReadAllLines("day3.txt").ToArray();

        var width = map[0].Length;
        var height = map.Length;
        var squares = 0;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var maxSide = Math.Min(width - x, height - y);
                for (int s = 1; s < maxSide; s++)
                {
                    if (map[y][x] == '#' && 
                        map[y + s][x] == '#' &&
                        map[y][x + s] == '#' &&
                        map[y + s][x + s] == '#')
                    {
                        // Console.WriteLine($"Found a square at ({x}, {y}) with side length {s}");
                        squares++;
                    }
                }
            }
        }
        Console.WriteLine($"Total squares found: {squares}");


        squares = 0;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var maxSide = Math.Min(width - x, height - y);
                for (int s = 1; s < maxSide; s++)
                {
                    var perimeter = GetPerimeter(map, x, y, s);
                    for (var pos = 0; pos < s; pos++)
                    {
                        if (SquareAt(perimeter, s, pos))
                        {
                            // Console.WriteLine($"Found a square at ({x}, {y}) with side length {s}");
                            squares++;
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Total rotated squares found: {squares}");
    }

    private static char[] GetPerimeter(string[] map, int x, int y, int s)
    {
        var perimeter = new char[4 * s];
        for (var i = 0; i < s; i++)
        {
            perimeter[i] = map[y][x + i]; // top
            perimeter[s + i] = map[y + i][x + s]; // right
            perimeter[2 * s + i] = map[y + s][x + s - i]; // bottom
            perimeter[3 * s + i] = map[y + s - i][x]; // left
        }
        return perimeter;
    }

    private static bool SquareAt(char[] perimeter, int s, int pos)
    {
        return perimeter[pos] == '#' &&
               perimeter[s + pos] == '#' &&
               perimeter[2 * s + pos] == '#' &&
               perimeter[3 * s + pos] == '#';
    }
}