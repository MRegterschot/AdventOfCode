namespace AdventOfCode.Days;

public class Day02 : Day<char[], int>
{
    protected override char[] Parse(string[] lines) => lines[0].ToCharArray();

    private readonly Dictionary<char, int> _checkpoints = new()
    {
        ['r'] = 1,
        ['o'] = 2,
        ['y'] = 3,
        ['g'] = 4,
        ['b'] = 5,
        ['v'] = 6
    };

    protected override int Part1(char[] input)
    {
        var result = 0;

        var lastCheckpoint = 'r';

        foreach (var checkpoint in input)
        {
            var diff = _checkpoints[checkpoint] - _checkpoints[lastCheckpoint];

            result += diff > 0
                ? diff
                : 6 - Math.Abs(diff);
            
            lastCheckpoint = checkpoint;
        }

        return result;
    }

    protected override int Part2(char[] input)
    {
        var comparer = Comparer<char>.Create((a, b) =>
            a == b
                ? 0
                : _checkpoints[a] == 1
                    ? -1
                    : _checkpoints[b] == 1
                        ? 1
                        : _checkpoints[b].CompareTo(_checkpoints[a]));
        
        var sortedInput = input.OrderBy(c => c, comparer);
        
        var result = 0;

        var lastCheckpoint = 'r';

        foreach (var checkpoint in sortedInput)
        {
            var diff = _checkpoints[checkpoint] - _checkpoints[lastCheckpoint];

            result += diff > 0
                ? diff
                : 6 - Math.Abs(diff);
            
            lastCheckpoint = checkpoint;
        }

        return result;
    }
}
