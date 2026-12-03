namespace AdventOfCode.Days;

public class Day03 : Day<string[], int>
{
    protected override string[] Parse(string[] lines) => lines;

    protected override int Part1(string[] input)
    {
        var result = 0;

        for (var row = 0; row < input.Length - 1; row++)
        {
            for (var col = 0; col < input[0].Length - 1; col++)
            {
                var colsToCheck = input[row].Length - col - 1;
                var rowsToCheck = input.Length - row - 1;
                var rangeToCheck = Math.Min(colsToCheck, rowsToCheck);

                for (var i = 1; i <= rangeToCheck; i++)
                {
                    if (input[row][col] == '#' &&
                        input[row][col + i] == '#' &&
                        input[row + i][col] == '#' &&
                        input[row + i][col + i] == '#'
                       )
                        result++;
                }
            }
        }
        
        return result;
    }

    protected override int Part2(string[] input)
    {
        var result = 0;

        for (var row = 0; row < input.Length - 1; row++)
        {
            for (var col = 0; col < input[0].Length - 1; col++)
            {
                var colsToCheck = input[row].Length - col - 1;
                var rowsToCheck = input.Length - row - 1;
                var rangeToCheck = Math.Min(colsToCheck, rowsToCheck);
                
                for (var i = 1; i <= rangeToCheck; i++)
                {
                    for (var rot = 1; rot <= i; rot++)
                    {
                        if (input[row][col + rot] == '#' &&
                            input[row + rot][col + i] == '#' &&
                            input[row + i - rot][col] == '#' &&
                            input[row + i][col + i - rot] == '#'
                           )
                            result++;
                    }
                }
            }
        }
        
        return result;
    }
}
