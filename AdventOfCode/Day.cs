namespace AdventOfCode;

/// <summary>
/// Base class for a puzzle day with typed input and output.
/// TInput is what the raw file is parsed into, TOutput is what both parts return.
/// </summary>
public abstract class Day<TInput, TOutput> : IDay
{
    protected abstract TInput Parse(string[] lines);

    protected abstract TOutput Part1(TInput input);
    protected abstract TOutput Part2(TInput input);

    /// <summary>Override to change how an answer is printed.</summary>
    protected virtual string Format(TOutput output) => output?.ToString() ?? "";

    // The input is parsed again for each part, so Part1 can safely modify it.
    string IDay.Part1(string[] lines) => Format(Part1(Parse(lines)));
    string IDay.Part2(string[] lines) => Format(Part2(Parse(lines)));
}
