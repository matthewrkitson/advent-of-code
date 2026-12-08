using System;
using System.IO;
using System.Linq;

public class Day4
{
    public static void Solution()
    {
        Console.WriteLine("=== Day 4 ===");

        var barcodes = File.ReadAllLines("day4.txt");
        var totalInstructions = 0;

        foreach (var barcodeString in barcodes)
        {
            totalInstructions += PatternLengthNeeded(barcodeString.ToArray());
        }

        Console.WriteLine($"Instructions needed: {totalInstructions}");

        var superMassiveBarCode = string.Join("", barcodes);
        var superMassiveInstructionCount = PatternLengthNeeded(superMassiveBarCode.ToArray());
        Console.WriteLine($"Super massive barcode instructions needed: {superMassiveInstructionCount}");
    }

    public static int PatternLengthNeeded(char[] barcode)
    {
        // Try patterns one by one until we find one that works.
        for (int l = 1; l <= barcode.Length; l++)
        {
            var blank = Enumerable.Repeat('?', l).ToArray();
            var pattern = barcode.Chunk(l).Aggregate(blank, (patternSoFar, p) => Apply(patternSoFar, p));
            if (pattern.Any(p => p == 'x'))
            {
                continue;
            }

            // Console.WriteLine($"Barcode: {P(barcode)}, pattern: {P(pattern)}, instructions: {l}");
            return l;
        }

        throw new InvalidOperationException("Could not find pattern for {P(barcode)} (pattern so far: {P(pattern)})");
    }

    public static string P(char[] pattern) => string.Join("", pattern);

    public static char[] Apply(char[] patternSoFar, char[] p)
    {
        // Console.WriteLine($"Applying {P(p)}");
        // Console.WriteLine($"         {P(patternSoFar)}");
        var newPatternSoFar = patternSoFar.ToArray();
        for (int i = 0; i < newPatternSoFar.Length; i++)
        {
            if (i < p.Length)
            {
                if (newPatternSoFar[i] == '?')
                {
                    newPatternSoFar[i] = p[i];
                }
                else if (p[i] != '?' && p[i] != newPatternSoFar[i])
                {
                    newPatternSoFar[i] = 'x';
                }
            }
        }

        // Console.WriteLine($"Result:  {P(newPatternSoFar)}");
        return newPatternSoFar;
    }
}