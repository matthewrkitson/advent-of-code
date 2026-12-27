using System;
using System.Linq;

public class Day8
{
    public static void Solution()
    {
        var seed = "kpscdgjf";
        var passwordStart = 1449L;
        var passwordLength = 16;
        Part1(seed, (int)passwordStart, passwordLength);
        Part2(seed, passwordStart, passwordLength);
        Part2(seed, passwordStart + 100000000000000L, passwordLength);
    }

    public static void Part1(string seed, int passwordStart, int passwordLength)
    {
        var extended = seed;
        for (int n = 1; extended.Length < passwordStart + passwordLength; n++)
        {
            extended += new string([.. extended.Substring(n - 1, n).Reverse()]);
        }

        Console.WriteLine("=== Day 8 ===");
        Console.WriteLine($"Password is {extended.Substring(passwordStart - 1, passwordLength)}");
    }

    public static void Part2(string seed, long passwordStart, int passwordLength)
    {
        var password = new string(
            Enumerable.Range(0, passwordLength)
            .Select(i => PasswordCharacterAt(seed, passwordStart - 1 + i))
            .ToArray());

        Console.WriteLine($"Password is {password}");
    }

    private static char PasswordCharacterAt(string seed, long index)
    {
        if (index < seed.Length)
        {
            return seed[(int)index];
        }

        var extensionIndex = index - seed.Length;
        var (ei, et) = PreviousTriangleNumber(extensionIndex);
        var blockIndex = extensionIndex - et;
        var reverseBlockIndex = ei - blockIndex;
        var indexInGeneratedString = ei + reverseBlockIndex;
        return PasswordCharacterAt(seed, indexInGeneratedString);
    }

    public static (long index, long value) PreviousTriangleNumber(long targetNumber)
    {
        if (targetNumber == 0) 
            return (0, 0);

        // 1. Cast to UInt128 so (8 * targetNumber + 1) cannot overflow long.MaxValue
        UInt128 target = (UInt128)targetNumber * 8 + 1;

        // 2. Initial approximation using double
        UInt128 r = (UInt128)Math.Sqrt((double)target);

        // 3. Exact integer adjustment (takes at most 1-2 iterations)
        while (r * r > target) r--;
        while ((r + 1) * (r + 1) <= target) r++;

        // 4. Compute index (n) and the exact triangular number safely
        long n = (long)((r - 1) >> 1);
        long value = (n % 2 == 0) 
            ? (n / 2) * (n + 1) 
            : n * ((n + 1) / 2);

        return (n, value);
    }
}