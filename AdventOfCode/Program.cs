using System.Diagnostics;
using System.Reflection;
using AdventOfCode;

// Usage: dotnet run -- [day] [--example]
//   no args   -> run the latest day that has a non-empty input file
//   5         -> run day 5
//   5 -e      -> run day 5 using Inputs/Day05.example.txt
var days = Assembly.GetExecutingAssembly().GetTypes()
    .Where(t => typeof(IDay).IsAssignableFrom(t) && t is { IsClass: true, IsAbstract: false })
    .Select(t => (Number: int.Parse(t.Name[3..]), Type: t))
    .OrderBy(d => d.Number)
    .ToList();

var useExample = args.Any(a => a is "-e" or "--example");
var dayArg = args.FirstOrDefault(a => int.TryParse(a, out _));
var dir = FindInputsDir();

// No day given: run the highest day whose input file has content.
var number = dayArg is not null
    ? int.Parse(dayArg)
    : days.Select(d => d.Number)
          .Where(n => new FileInfo(Path.Combine(dir, $"Day{n:00}.txt")) is { Exists: true, Length: > 0 })
          .DefaultIfEmpty(days.First().Number)
          .Max();

var day = days.FirstOrDefault(d => d.Number == number);
if (day.Type is null)
{
    Console.WriteLine($"Day {number} not found.");
    return;
}

var file = Path.Combine(dir, $"Day{number:00}{(useExample ? ".example" : "")}.txt");
if (!File.Exists(file))
{
    Console.WriteLine($"Missing input file: {file}");
    return;
}

var input = File.ReadAllLines(file);
var instance = (IDay)Activator.CreateInstance(day.Type)!;

Console.WriteLine($"Day {number}{(useExample ? " (example)" : "")}");
Run("Part 1", instance.Part1);
Run("Part 2", instance.Part2);

void Run(string label, Func<string[], string> part)
{
    var sw = Stopwatch.StartNew();
    var result = part(input);
    sw.Stop();
    Console.WriteLine($"  {label}: {result}  ({sw.ElapsedMilliseconds} ms)");
}

// Walk up from the build output to find the project's Inputs folder.
static string FindInputsDir()
{
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null)
    {
        var candidate = Path.Combine(dir.FullName, "Inputs");
        if (Directory.Exists(candidate) && File.Exists(Path.Combine(dir.FullName, "AdventOfCode.csproj")))
            return candidate;
        dir = dir.Parent;
    }
    return Path.Combine(Directory.GetCurrentDirectory(), "Inputs");
}
