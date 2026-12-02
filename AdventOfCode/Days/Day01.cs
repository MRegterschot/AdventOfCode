namespace AdventOfCode.Days;

public class Day01 : Day<List<int>, int>
{
    protected override List<int> Parse(string[] lines) => Parsers.Numbers(lines);

    protected override int Part1(List<int> input)
    {
        var numberDict = new Dictionary<int, int>();

        foreach (var number in input)
        {
            numberDict.TryAdd(number, 0);

            numberDict[number]++;
        }

        var orderedNumbers = numberDict.OrderByDescending(x => x.Value).ToList();

        if (orderedNumbers.Count < 3)
            return 0;
        
        var result = orderedNumbers[0].Key * orderedNumbers[1].Key * orderedNumbers[2].Key;

        return result;
    }

    protected override int Part2(List<int> input)
    {
        var numberDict = new Dictionary<int, int>();

        foreach (var number in input)
        {
            numberDict.TryAdd(number, 0);

            numberDict[number]++;
        }

        var orderedNumbers = numberDict.OrderBy(x => x.Value).ToList();

        if (orderedNumbers.Count < 3)
            return 0;
        
        var result = orderedNumbers[0].Key * orderedNumbers[1].Key * orderedNumbers[2].Key;

        return result;
    }
}
