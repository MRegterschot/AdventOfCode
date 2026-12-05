namespace AdventOfCode.Days;

public class Day05 : Day<string[], int>
{
    protected override string[] Parse(string[] lines) => lines[0].Split(" ").Select(x => x.Trim('[', ']')).ToArray();

    protected override int Part1(string[] input)
    {
        var combinations = input.Select(a => new List<string> { a })
            .Concat(from a in input from b in input select new List<string> { a, b })
            .Concat(from a in input from b in input from c in input select new List<string> { a, b, c })
            .ToList();
        
        var set = new HashSet<int>();

        foreach (var combination in combinations)
        {
            var result = 0;
            foreach (var button in combination)
            {
                var firstChar = button[0];
                var firstCharInt = firstChar - '0';

                switch (firstChar)
                {
                    case '*': 
                        result *= button.Last() - '0';
                        break;
                    case '/':
                        result /= button.Last() - '0';
                        break;
                    case 'o':
                        var octal = new List<int>();
                        while (result > 0)
                        {
                            octal.Insert(0, result % 8);
                            result /= 8;
                        }
                        result = ToInt(octal);
                        break;
                    case 'b':
                        var list = ToIntList(result);
                        if (list.Count == 0)
                            break;
                        list.RemoveAt(list.Count - 1);
                        result = ToInt(list);
                        break;
                    default:
                        if (button.Length == 1)
                        {
                            result = result * 10 + firstCharInt;
                            break;
                        }

                        var replaceWith = button.Last() - '0';

                        var intList = ToIntList(result);
                        
                        if (intList.Count == 0 && firstCharInt == 0)
                            intList.Add(replaceWith);

                        intList = intList.Select(x => x == firstCharInt ? replaceWith : x).ToList();
                        result = ToInt(intList);
                        break;
                }
            }
            set.Add(result);
        }

        return set.Sum();
    }

    protected override int Part2(string[] input)
    {
        var seen = new HashSet<int> { 0 };
        var queue = new Queue<int>();
        queue.Enqueue(0);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            foreach (var button in input)
            {
                var result = current;
                var firstChar = button[0];
                var firstCharInt = firstChar - '0';
                var lastCharInt = button.Last() - '0';

                switch (firstChar)
                {
                    case '*':
                        var val = result * lastCharInt;
                        if (val < 10000)
                            result = val;
                        break;
                    case '/':
                        result /= lastCharInt;
                        break;
                    case 'o':
                        var octal = new List<int>();
                        var copy = result;
                        while (copy > 0)
                        {
                            octal.Insert(0, copy % 8);
                            copy /= 8;
                        }

                        var oct = ToInt(octal);
                        if (oct < 10000)
                            result = oct;
                        break;
                    case 'b':
                        var list = ToIntList(result);
                        if (list.Count == 0)
                            break;
                        list.RemoveAt(list.Count - 1);
                        result = ToInt(list);
                        break;
                    default:
                        if (button.Length == 1)
                        {
                            var res = result * 10 + firstCharInt;
                            if (res < 10000)
                                result = res;
                            break;
                        }

                        var replaceWith = lastCharInt;
                        var intList = ToIntList(result);

                        if (intList.Count == 0 && firstCharInt == 0)
                            intList.Add(replaceWith);

                        intList = intList.Select(x => x == firstCharInt ? replaceWith : x).ToList();
                        result = ToInt(intList);
                        break;
                }

                if (seen.Add(result))
                    queue.Enqueue(result);
            }
        }

        return seen.Sum();
    }

    private static List<int> ToIntList(int n) =>
        n == 0 ? [] : n.ToString().Select(c => c - '0').ToList();

    private static int ToInt(List<int> digits) => digits.Aggregate(0, (acc, d) => acc * 10 + d);
}
