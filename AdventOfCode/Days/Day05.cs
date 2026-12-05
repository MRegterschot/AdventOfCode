namespace AdventOfCode.Days;

public class Day05 : Day<string[], int>
{
    protected override string[] Parse(string[] lines) => Replace(lines[0], [']', '['], "").Split(" ");
    private static string Replace(string s, char[] separators, string newVal)
    {
        var temp = s.Split(separators, StringSplitOptions.RemoveEmptyEntries);
        return String.Join( newVal, temp );
    }
    
    protected override int Part1(string[] input)
    {
        HashSet<int> foundResults = [0];
        foreach (var firstItem in input)
        {
            int firstNumber = ApplyInstruction(0, firstItem);
            foundResults.Add(firstNumber);
            
            foreach (var secondItem in input)
            {
                int secondNumber = ApplyInstruction(firstNumber, secondItem);
                foundResults.Add(secondNumber);
                
                foreach (var thirdItem in input)
                {
                    foundResults.Add(ApplyInstruction(secondNumber, thirdItem));
                }
            }
        }
        return foundResults.Sum();
    }
    
    protected override int Part2(string[] input)
    {
        HashSet<int> foundResults = [0];
        AttemptAllButtons(0, input, foundResults);
        return foundResults.Sum();
    }

    private void AttemptAllButtons(int curNumber, string[] instructions, HashSet<int> resultSet)
    {
        foreach (var instruction in instructions)
        {
            int newNumber = ApplyInstruction(curNumber, instruction);
            if (newNumber / 10000 < 1)
            {
                if (resultSet.Add(newNumber))
                    AttemptAllButtons(newNumber, instructions, resultSet);
            }
        }
    }

    private int ApplyInstruction(int number, string instruction)
    {
        switch (instruction)
        {
            case "oct":
                number = Convert.ToInt32(Convert.ToString(number, 8));
                break;
            case "bksp":
                number /= 10;
                break;
            default:
                if (instruction.Contains("->"))
                {
                    string[] numbers = instruction.Split("->");
                    number = Convert.ToInt32(number.ToString().Replace(numbers[0], numbers[1]));
                }
                else if (instruction.Contains('*'))
                {
                    int multiplier = Convert.ToInt32("" + instruction[^1]);
                    number *= multiplier;
                }
                else if (instruction.Contains('/'))
                {
                    int divisor = Convert.ToInt32("" + instruction[^1]);
                    number /= divisor;
                }
                else
                {
                    number = number * 10 + Convert.ToInt32(instruction);
                }
                break;
        }

        return number;
    }
}
