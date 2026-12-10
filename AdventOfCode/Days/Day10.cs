using System.Collections.Specialized;
using System.Numerics;
using Microsoft.VisualBasic.FileIO;

namespace AdventOfCode.Days;

public class Day10 : Day<string[], ulong>
{
    protected override string[] Parse(string[] lines) => lines;

    protected override ulong Part1(string[] input)
    {
        List<Group> groups = CreateGroups(input);
        ulong result = 1;
            
        foreach (var group in groups)
        {
            ulong groupInstructionCount = group.GetInstructionCount();
            Console.WriteLine(groupInstructionCount);
            result *= groupInstructionCount;
        }
        
        return result;
    }

    private List<Group> CreateGroups(string[] input)
    {
        List<Group> groups = [new()];
        for (int y = 0; y < input.Length; y++)
        {
            string line = input[y];
            if (line.Length == 0)
            {
                groups.Add(new Group());
                continue;
            }

            Group curGroup = groups[^1];
            for (int x = 0; x < line.Length; x++)
                if(line[x] == '@')
                    curGroup.Robots.Add(new Robot(new Vector2(x, curGroup.Grid.Count), curGroup));
            
            curGroup.Grid.Add(line);
        }

        return groups;
    }

    protected override ulong Part2(string[] input)
    {
        return 0;
    }
}

    public class Path(Vector2 position, ulong steps, List<Vector2> visited)
    {
        public readonly List<Vector2> Visited = visited;
        public Vector2 Position = position;
        public ulong Steps = steps;
        public bool Solved;
    }
    public class Group
    {
        public readonly List<Robot> Robots = [];
        public readonly List<string> Grid = [];

        public ulong GetInstructionCount()
        {
            ulong result = 0;
            foreach (var bot in Robots)
            {
                result += bot.GetMinStepCount();
            }
            return result;
        }
        
    }

    public class Robot(Vector2 startPosition, Group parent)
    {
        private Vector2 StartPosition = startPosition;
        private Group Parent = parent;
        private List<Path> UnsolvedPaths = [];
        private List<Path> SolvedPaths = [];
        private ulong CurrentBestPath = ulong.MaxValue;

        public ulong GetMinStepCount()
        {
            if(SolvedPaths.Count == 0)
                SolvePaths();
            
            if (CurrentBestPath == int.MaxValue)
                throw new Exception("No solved path found");

            return CurrentBestPath;
        }
        private void SolvePaths()
        {
            char[] walkable = ['.', '@', 'S'];
            UnsolvedPaths.Add(new Path(StartPosition, 0, new()));

            while (UnsolvedPaths.Count > 0)
            {
                foreach (var path in UnsolvedPaths.ToList())
                {
                    List<Vector2> candidatePositions = [];
                    path.Visited.Add(path.Position);
                    
                    if (path.Steps >= CurrentBestPath)
                    {
                        UnsolvedPaths.Remove(path);
                        continue;
                    }
                    if (path.Solved)
                    {
                        SolvedPaths.Add(path);
                        UnsolvedPaths.Remove(path);
                        continue;
                    }

                    int x = (int)path.Position.X;
                    int y = (int)path.Position.Y;
                    if (Parent.Grid[y][x] == 'S')
                    {
                        path.Solved = true;
                        if (path.Steps < CurrentBestPath)
                            CurrentBestPath = path.Steps;
                        continue;
                    }

                    // down
                    Vector2 down = new Vector2(x, y + 1);
                    if(Parent.Grid.Count > y + 1 && !path.Visited.Contains(down) && walkable.Contains(Parent.Grid[y+1][x]))
                        candidatePositions.Add(down);
                    // up
                    Vector2 up = new Vector2(x, y - 1);
                    if(y - 1 >= 0 && !path.Visited.Contains(up) && walkable.Contains(Parent.Grid[y-1][x]))
                        candidatePositions.Add(up);
                    
                    // right
                    Vector2 right = new Vector2(x + 1, y);
                    if(Parent.Grid.First().Length > x + 1 && !path.Visited.Contains(right) && walkable.Contains(Parent.Grid[y][x+1]))
                        candidatePositions.Add(right);
                    
                    // left
                    Vector2 left = new Vector2(x - 1, y);
                    if(x - 1 >= 0 && !path.Visited.Contains(left) && walkable.Contains(Parent.Grid[y][x-1]) )
                        candidatePositions.Add(left);

                    if (candidatePositions.Count == 0)
                    {
                        UnsolvedPaths.Remove(path);
                        continue;
                    }

                    path.Steps++;

                    for (int i = 1; i < candidatePositions.Count; i++)
                    {
                        Path newPath = new Path(candidatePositions[i], path.Steps, new(path.Visited));
                        UnsolvedPaths.Add(newPath);
                    }

                    path.Position = candidatePositions[0];
                }
            }
        }
    }