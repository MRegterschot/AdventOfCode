namespace AdventOfCode.Days;

public class Day08 : Day<string[], string>
{
    protected override string[] Parse(string[] lines) => lines;

    protected override string Part1(string[] input)
    {
        string seed = input[0].Split(": ")[1];
        int passStartIndex = Convert.ToInt32(input[1].Split(": ")[1]);
        int passLength = Convert.ToInt32( input[2].Split(": ")[1]);

        int n = 1;
        while (seed.Length < passStartIndex + passLength)
        {
            var reversed = seed.Substring(n - 1, n).Reverse();
            
            string toAdd = String.Concat(reversed.Where(reversed.Contains));
            seed += toAdd;
            
            n++;
        }

        return seed.Substring(passStartIndex - 1, passLength);
    }

    protected override string Part2(string[] input)
    {
        string seed = input[0].Split(": ")[1];
        double passStartIndex = Convert.ToDouble(input[1].Split(": ")[1]) + 100000000000000L;
        int passLength = Convert.ToInt32( input[2].Split(": ")[1]);

        string result = "";
        
        for (int i = 0; i < passLength; i++)
        {
            double curIndex = passStartIndex + i;

            while (curIndex > seed.Length)
            {
                double step = GetStep(curIndex, seed.Length);
                double n = Math.Abs(GetTriangleNumber(step) - step - curIndex + seed.Length);
                curIndex = step * 2 - n;
            }
            result += seed[(int)curIndex - 1];
        }

        return result;
    }
    
    private static double GetStep(double x, int seedLength)
    {
        if (x <= seedLength)
            throw new ArgumentOutOfRangeException(nameof(x), "Input must be after the seed.");
        
        double output = (1 + Math.Sqrt(8.0 * x - (8 * (seedLength + 1) - 1))) / 2.0f;
        
        return Math.Floor(output);
    }
    
    static double GetTriangleNumber(double n)
    {
        if (n < 1) return 0;
        return n * (n + 1) / 2;
    }
}
