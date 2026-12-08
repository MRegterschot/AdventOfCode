namespace AdventOfCode.Days;

public class Day08 : Day<string[], string>
{
    protected override string[] Parse(string[] lines) => lines;

    protected override string Part1(string[] input)
    {
        var seed = input[0].Split(" ").Last();
        var start = int.Parse(input[1].Split(" ").Last());
        var length = int.Parse(input[2].Split(" ").Last());

        var n = 1;
        
        while (seed.Length < start + length)
        {
            var substring = seed.Substring(n - 1, n);
            var charArray = substring.ToCharArray();
            Array.Reverse(charArray);
            seed += new string(charArray);
            n++;
        }

        return seed.Substring(start-1, length);
    }

    protected override string Part2(string[] input)
    {
        var seed = input[0].Split(" ").Last();
        var start = int.Parse(input[1].Split(" ").Last()) + 100000000000000;
        var length = int.Parse(input[2].Split(" ").Last());

        var result = "";

        for (var i = 0; i < length; i++)
        {
            result += GetChar(seed, start + i);
        }

        return result;
    }

    private static char GetChar(string seed, long start)
    {
        while (true)
        {
            var (group, index) = GetGroup(start - seed.Length);

            var n = group * 2 - 1 - index;

            if (n <= seed.Length) return seed[n - 1];
            start = n;
        }
    }

    private static (int group, int index) GetGroup(long start)
    {
        var index = 0;
        
        var n = (Math.Sqrt(start * 8 + 1) - 1) / 2;

        while (!double.IsInteger(n))
        {
            index++;
            n = (Math.Sqrt((start + index) * 8 + 1) - 1) / 2;
        }

        var group = (int)n;
        
        return (group, group - index - 1);
    }
}
