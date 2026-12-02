namespace AdventOfCode;

/// <summary>Common ways to turn the input lines into data.</summary>
public static class Parsers
{
    /// <summary>One number per line, blank lines skipped.</summary>
    public static List<int> Numbers(string[] lines) =>
        lines.Where(l => !string.IsNullOrWhiteSpace(l)).Select(int.Parse).ToList();

    /// <summary>Several numbers per line, separated by spaces, tabs or commas.</summary>
    public static List<int[]> NumberRows(string[] lines) =>
        lines.Where(l => !string.IsNullOrWhiteSpace(l))
             .Select(l => l.Split(new[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries)
                           .Select(int.Parse)
                           .ToArray())
             .ToList();

    /// <summary>A character grid, indexed as grid[row][column].</summary>
    public static char[][] Grid(string[] lines) =>
        lines.Where(l => l.Length > 0).Select(l => l.ToCharArray()).ToArray();
}
