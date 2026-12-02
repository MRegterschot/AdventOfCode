# Advent of Code

A small C# (.NET 8) template for solving [Advent of Code](https://adventofcode.com) puzzles.
It finds your day classes, reads that day's input file, runs both parts and prints the answers with timings.

## Branches

- **`main`**: the empty template. Every day returns `"TODO"`.
- **Personal branches** (such as `Marijn`): one person's solutions, built on top of `main`.

To start your own solutions, make a branch from `main`:

```sh
git switch main
git switch -c <your-name>
```

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Getting started

1. Clone the repository and open `AdventOfCode.sln` in Rider, Visual Studio or VS Code.
2. Copy your puzzle input from the website into `AdventOfCode/Inputs/DayNN.txt` (e.g. `Day01.txt`).
3. Implement the day in `AdventOfCode/Days/DayNN.cs`.
4. Run it (see below).

> Puzzle inputs are **not** committed. Advent of Code asks people not to share their inputs,
> so `.gitignore` excludes `Inputs/*.txt`. Everyone keeps their own inputs locally.

## Running

From the repository root:

```sh
dotnet run --project AdventOfCode              # latest day that has a non-empty input file
dotnet run --project AdventOfCode -- 5         # day 5
dotnet run --project AdventOfCode -- 5 -e      # day 5 using Inputs/Day05.example.txt
```

`-e` / `--example` reads `DayNN.example.txt` instead of `DayNN.txt`. Paste the small example
from the puzzle text in there to check your solution against the expected answer.
Example files are allowed in git, because they come from the public puzzle text.

Output looks like this:

```
Day 5
  Part 1: 1234  (3 ms)
  Part 2: 5678  (12 ms)
```

## Writing a solution

Each day is a class `DayNN` in `AdventOfCode/Days` that inherits from `Day<TInput, TOutput>`:

- `TInput` is what the raw lines are parsed into.
- `TOutput` is the type both parts return.

```csharp
namespace AdventOfCode.Days;

public class Day05 : Day<List<int>, int>
{
    protected override List<int> Parse(string[] lines) => Parsers.Numbers(lines);

    protected override int Part1(List<int> input) => input.Sum();

    protected override int Part2(List<int> input) => input.Max();
}
```

Notes:

- The input is parsed again for each part, so `Part1` can safely change its input.
- Override `Format(TOutput output)` if an answer should be printed differently.
- Classes are found by name (`Day` + number), so a new `DayNN` class is picked up automatically.

### Parsers

`Parsers.cs` has helpers for common input shapes:

| Helper                     | Input shape                                    | Result         |
| -------------------------- | ---------------------------------------------- | -------------- |
| `Parsers.Numbers(lines)`   | one number per line                            | `List<int>`    |
| `Parsers.NumberRows(lines)`| several numbers per line (space, tab or comma) | `List<int[]>`  |
| `Parsers.Grid(lines)`      | a character grid                               | `char[][]` (`grid[row][col]`) |

If none fit, use `string[]` as `TInput` and parse the lines yourself in `Parse`.

## Project layout

```
AdventOfCode.sln
AdventOfCode/
├── Program.cs      # command-line runner: picks the day, reads the input, times both parts
├── IDay.cs         # interface the runner uses
├── Day.cs          # typed base class: Parse, Part1, Part2, Format
├── Parsers.cs      # input parsing helpers
├── Days/           # Day01.cs … Day31.cs
└── Inputs/         # DayNN.txt (your inputs, ignored) and DayNN.example.txt
```
