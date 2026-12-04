using System.Text;

namespace AdventOfCode.Days;

public class Day04 : Day<string[], int>
{
    protected override string[] Parse(string[] lines) => lines;

    protected override int Part1(string[] input)
    {
        int result = 0;

        foreach (var line in input)
        {
            for (int i = 0; i < line.Length; i++)
            {
                bool failedToSolve = false;
                int patternLength = i + 1;
                string curPattern = line.Substring(0, patternLength);

                List<string> subStrings = Enumerable.Range(1, line.Length / patternLength)
                    .Select(j => line.Substring(j * patternLength, (j * patternLength + patternLength <= line.Length) ? patternLength : line.Length - j * patternLength)).ToList();
                foreach (var subString in subStrings)
                {
                    for (int j = 0; j < subString.Length; j++)
                    {
                        if (curPattern[j] == subString[j] || subString[j] == '?')
                            continue;

                        if (curPattern[j] == '?')
                        {
                            curPattern = new StringBuilder(curPattern) { [j] = subString[j] }.ToString();
                            continue;
                        }

                        failedToSolve = true;
                        break;
                    }

                    if (failedToSolve)
                        break;
                }

                if (!failedToSolve)
                {
                    result += patternLength;
                    break;
                }
            }
        }
        
        return result;
    }

    protected override int Part2(string[] input)
    {
        return Part1([String.Join("",input)]);
    }
}
