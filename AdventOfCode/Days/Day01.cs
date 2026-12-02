namespace AdventOfCode.Days;

public class Day01 : Day<List<int>, int>
{
    protected override List<int> Parse(string[] lines) => Parsers.Numbers(lines);

    protected override int Part1(List<int> input)
    {
        Dictionary<int, int> counts = new Dictionary<int, int>();

        foreach (var item in input)
        {
            if (!counts.TryAdd(item, 1))
            {
                counts[item]++;
            }
        }

        List<int> idsInOrder = counts.OrderByDescending(item => item.Value).Select(item => item.Key).ToList();

        return idsInOrder[0] * idsInOrder[1] * idsInOrder[2];
    }

    protected override int Part2(List<int> input)
    {
        Dictionary<int, int> counts = new Dictionary<int, int>();

        foreach (var item in input)
        {
            if (!counts.TryAdd(item, 1))
            {
                counts[item]++;
            }
        }

        List<int> idsInOrder = counts.OrderByDescending(item => item.Value).Select(item => item.Key).ToList();

        return idsInOrder[^1] * idsInOrder[^2] * idsInOrder[^3];
    }
}
