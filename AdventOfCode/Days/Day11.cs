namespace AdventOfCode.Days;

public class Day11 : Day<string[], string>
{
    protected override string[] Parse(string[] lines) => lines;

    protected override string Part1(string[] input)
    {
        long result = 2026;
        
        foreach (var line in input)
        {
            string[] split = line.Split(" = ")[1].Split(" if ");
            if (split.Length > 1)
            {
                // Skipped condition
                long conditionValue = Convert.ToInt64(split[1].Split('>', '<')[1]);
                if (split[1].Contains(">") && result <= conditionValue)
                    continue;
                if (split[1].Contains("<") && result >= conditionValue)
                    continue;
            }
            
            string formula = split[0];

            bool accFirst = formula[0] == 'a';
            bool addition = formula.Contains('+');
            long value = Convert.ToInt64(formula.Split([" - ", " + "], StringSplitOptions.None)[accFirst ? 1 : 0]);
            
            if (!addition)
                result = accFirst ? result - value : value - result;
            else
                result += value;
            
        }
        
        return result.ToString();
    }
    
    
    
    protected override string Part2(string[] input)
    {
        // Prob do some thing where you split at every condition and store what values you can put to still reach the number you already had.
        // Idk don't have time today
        return "TODO";
    }
}
