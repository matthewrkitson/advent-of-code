using System;
using System.Data;
using System.IO;
using System.Linq;
using Rule = System.Func<char[][], int, int, (char, bool)>;

public class Day9
{
    [Flags]
    private enum Connections
    {
        None = 0,
        Above = 1,
        Left = 2,
        Below = 4,
        Right = 8
    }

    public static void Solution()
    {
        var core = File.ReadAllLines("day9.txt");

        var rules = new Rule[] {
            UnconstrainedNeighboursRule,
            ConstrainedNeighboursRule,
        };

        var (paddedBoard, width, height) = PadBoard(core);
        ApplyRules(paddedBoard, width, height, rules);
        var completedBoard = UnpadBoard(paddedBoard);
        var printingCost = CalculateCost(completedBoard, width, height);
        Console.WriteLine("=== Day 9 ===");
        Console.WriteLine($"Printing cost: {printingCost} ms");
    }

    private static (char[][], int width, int height) PadBoard(string[] core)
    {
        var width = core[0].Length;
        var height = core.Length;

        return ([ new string('#', width + 2).ToArray(),
                  .. core.Select(line => $"#{line}#".ToCharArray()),
                  new string('#', width + 2).ToArray() ],
                width,
                height);
    }

    private static char[][] UnpadBoard(char[][] board)
    {
        return [.. board[1..^1].Select(row => row[1..^1])];
    }

    private static void ApplyRules(char[][] board, int width, int height, Rule[] rules)
    {
        bool changesWereMade;
        do
        {
            changesWereMade = false;
            for (int y = 1; y < height + 2; y++)
            {
                for (int x = 1; x < width + 2; x++)
                {
                    if (board[y][x] != '.') { continue; }

                    var (suggestion, suggested) = ('X', false);
                    foreach (var rule in rules)
                    {
                        (suggestion, suggested) = rule(board, x, y);
                        if (suggested)
                        {
                            board[y][x] = suggestion;
                            changesWereMade = true;
                            break;
                        }
                    }
                }
            }
        }
        while (changesWereMade);
    }

    private static (char, bool) UnconstrainedNeighboursRule(char[][] board, int x, int y)
    {
        var connections = Connections.None;
        connections |= ".F7|".Contains(board[y - 1][x]) ? Connections.Above : Connections.None;
        connections |= ".J7-".Contains(board[y][x + 1]) ? Connections.Right : Connections.None;
        connections |= ".JL|".Contains(board[y + 1][x]) ? Connections.Below : Connections.None;
        connections |= ".FL-".Contains(board[y][x - 1]) ? Connections.Left : Connections.None;

        var connection = connections switch
        {
            Connections.Above | Connections.Below => '|',
            Connections.Above | Connections.Left  => 'J',
            Connections.Above | Connections.Right => 'L',
            Connections.Below | Connections.Left  => '7',
            Connections.Below | Connections.Right => 'F',
            Connections.Right | Connections.Left  => '-',
            _ => board[y][x]
        };

        return (connection, connection != board[y][x]);
    }

    private static (char, bool) ConstrainedNeighboursRule(char[][] board, int x, int y)
    {
        var connections = Connections.None;
        connections |= "F7|".Contains(board[y - 1][x]) ? Connections.Above : Connections.None;
        connections |= "J7-".Contains(board[y][x + 1]) ? Connections.Right : Connections.None;
        connections |= "JL|".Contains(board[y + 1][x]) ? Connections.Below : Connections.None;
        connections |= "FL-".Contains(board[y][x - 1]) ? Connections.Left : Connections.None;

        var connection = connections switch
        {
            Connections.Above | Connections.Below => '|',
            Connections.Above | Connections.Left  => 'J',
            Connections.Above | Connections.Right => 'L',
            Connections.Below | Connections.Left  => '7',
            Connections.Below | Connections.Right => 'F',
            Connections.Right | Connections.Left  => '-',
            _ => board[y][x]
        };

        return (connection, connection != board[y][x]);
    }

    private static long CalculateCost(char[][] board, int width, int height)
    {
        int BaseCost(char c) => c switch
        {
            '|' => 2,
            '-' => 3,
            'F' => 5,
            '7' => 7,
            'L' => 11,
            'J' => 13,
            _ => 0
        };

        long total = 0;
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var factor = 1 + y + 1000 * x;
                var cost = BaseCost(board[y][x]) * factor;
                total += cost;
            }
        }

        return total;
    }

    private static void PrintBoard(char[][] board)
    {
        foreach (var row in board)
        {
            Console.WriteLine(string.Join("", row[..]));
        }

    }
}