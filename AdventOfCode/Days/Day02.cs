namespace AdventOfCode.Days;

public class Day02 : Day<char[], int>
{
    protected override char[] Parse(string[] lines) => lines[0].ToCharArray();

    protected override int Part1(char[] input)
    {
        Dictionary<char, char> order = new Dictionary<char, char> {{'r','o'}, {'o','y'}, {'y','g'}, {'g','b'}, {'b','v'}, {'v','r'}};
        char curPosition = 'r';
        int result = 0;

        foreach (var item in input)
        {
            do
            {
                curPosition = order[curPosition];
                result++;
            } while (curPosition != item);
        }

        return result;
    }

    protected override int Part2(char[] input)
    {
        Dictionary<char, int> order = new Dictionary<char, int> { {'r', 6}, {'o', 1}, {'y', 2}, {'g', 3}, {'b', 4}, {'v', 5}};
        input = input.OrderByDescending(item => order[item]).ToArray();
        
        Dictionary<char, char> next = new Dictionary<char, char> {{'r','o'}, {'o','y'}, {'y','g'}, {'g','b'}, {'b','v'}, {'v','r'}};
        char curPosition = 'r';
        int result = 0;
        

        foreach (var item in input)
        {
            do
            {
                curPosition = next[curPosition];
                result++;
            } while (curPosition != item);
        }

        return result;
    }
}
