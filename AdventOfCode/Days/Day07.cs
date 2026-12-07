using System.Data;
using System.Diagnostics;
using System.Numerics;

namespace AdventOfCode.Days;

public enum InstructionType
{
    at,
    from,
    between
}
public record struct Instruction
{
    public string key;
    public InstructionType type;
    public Vector2? posPayload;
    public string[]? keyPayload;
}

public class Day07 : Day<Dictionary<string, List<Instruction>>, string>
{

    Dictionary<string, List<Instruction>> Instructions = new Dictionary<string, List<Instruction>>();

    private Dictionary<string, Vector2> Positions = new Dictionary<string, Vector2>();
    
    protected override Dictionary<string, List<Instruction>> Parse(string[] lines)
    {
        foreach (var line in lines)
        {
            string[] spaceSplit = line.Split(" ");
            string key = spaceSplit.First();
            Instruction instruction = new Instruction {key = key};

            if (spaceSplit.Contains("at"))
            {
                instruction.type = InstructionType.at;
                string[] cords = spaceSplit[^1].Split(",");
                instruction.posPayload = new Vector2(Convert.ToInt32(cords[0]), Convert.ToInt32(cords[1]));
            }else if (spaceSplit.Contains("from"))
            {
                instruction.type = InstructionType.from;
                instruction.keyPayload = [spaceSplit[^1]];
                string[] cords = spaceSplit[2].Split(",");
                instruction.posPayload = new Vector2(Convert.ToInt32(cords[0]), Convert.ToInt32(cords[1]));
            }else if (spaceSplit.Contains("between"))
            {
                instruction.type = InstructionType.between;
                instruction.keyPayload = [spaceSplit[^1], spaceSplit[^3]];
            }
            else
            {
                Console.WriteLine("Input contains invalid data");
            }
            
            if (!Instructions.TryAdd(key, [instruction]))
                Instructions[key].Add(instruction);
        }

        return Instructions;
    }

    protected override string Part1(Dictionary<string, List<Instruction>> input)
    {
        #if DEBUG
        foreach (var pair in Instructions)
        {
            foreach (var instruction in pair.Value)
            {
                string fullString = $"{pair.Key} {instruction.type.ToString()}";
                if (instruction.keyPayload != null)
                {
                    fullString += $" KeyPayload:";
                    foreach (var key in instruction.keyPayload)
                    {
                        fullString += $" {key}";
                    }
                }
                if (instruction.posPayload != null)
                {
                    fullString += $" PosPayload: {instruction.posPayload.Value.X} {instruction.posPayload.Value.Y}";
                }
                Console.WriteLine(fullString);
            }
        }
        
        #endif

        Vector2 shovelPos = FetchPosition("SHOVEL") ?? throw new Exception("SHOVEL not found");
        return $"{shovelPos.X},{shovelPos.Y}";
    }

    private Vector2? FetchPosition(string key, HashSet<string>? visiting = null)
    {
        visiting ??= new HashSet<string>();

        if (Positions.TryGetValue(key, out Vector2 pos))
            return pos;

        if (!visiting.Add(key))
            return null;

        Vector2? result = null;

        if (Instructions.TryGetValue(key, out var own))
        {
            foreach (Instruction instruction in own)
            {
                result = NormalFetch(key, instruction, visiting);
                if (result != null) 
                    break;
            }
        }

        if (result == null)
        {
            foreach (Instruction instruction in Instructions.Values.SelectMany(v => v).Where(i => i.keyPayload != null && i.keyPayload.Contains(key)))
            {
                result = ReverseFetch(key, instruction, visiting);
                if (result != null) 
                    break;
            }
        }

        visiting.Remove(key);

        if (result != null)
            Positions[key] = result.Value;

        return result;
    }

    private Vector2? ReverseFetch(string key, Instruction instruction, HashSet<string> visiting)
    {
        switch (instruction.type)
        {
            case InstructionType.from:
            {
                if (instruction.posPayload == null)
                    throw new Exception("From type instruction has invalid posPayload");
                if (FetchPosition(instruction.key, visiting) is not { } fromPos) return null;
                return fromPos - instruction.posPayload.Value;
            }
            case InstructionType.between:
            {
                if (instruction.keyPayload == null || instruction.keyPayload.Length != 2)
                    throw new Exception("Between type instruction has invalid keyPayload");
                Vector2? mid = FetchPosition(instruction.key, visiting);
                if (mid == null) 
                    return null;
                Vector2? other = FetchPosition(instruction.keyPayload.First(k => k != key), visiting);
                if (other == null) 
                    return null;
                return mid + (mid - other);
            }
            default:
                return null; // at not possible
        }
    }

    private Vector2? NormalFetch(string key, Instruction instruction, HashSet<string> visiting)
    {
        switch (instruction.type)
        {
            case InstructionType.at:
                if (instruction.posPayload == null)
                    throw new Exception("At type instruction has no posPayload");
                return instruction.posPayload.Value;

            case InstructionType.between:
            {
                if (instruction.keyPayload == null || instruction.keyPayload.Length != 2)
                    throw new Exception("Between type instruction has invalid keyPayload");
                Vector2? pos1 = FetchPosition(instruction.keyPayload[0], visiting);
                if (pos1 == null)
                    return null;
                Vector2? pos2 = FetchPosition(instruction.keyPayload[1], visiting);
                if (pos2 == null)
                    return null;
                return (pos1 + pos2) / 2;
            }

            case InstructionType.from:
            {
                if (instruction.keyPayload == null || instruction.keyPayload.Length != 1)
                    throw new Exception("From type instruction has invalid keyPayload");
                if (instruction.posPayload == null)
                    throw new Exception("From type instruction has invalid posPayload");
                Vector2? fromPos = FetchPosition(instruction.keyPayload[0], visiting);
                if (fromPos == null)
                    return null;
                return fromPos + instruction.posPayload.Value;
            }
        }

        throw new Exception($"New enum type not added to switch case in {nameof(NormalFetch)}");
    }

    protected override string Part2(Dictionary<string, List<Instruction>> input)
    {
        Vector2 pos = FetchPosition("X") ?? throw new Exception("X not found");
        return $"{pos.X},{pos.Y}";
    }
}
