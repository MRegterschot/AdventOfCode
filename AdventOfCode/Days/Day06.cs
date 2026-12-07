namespace AdventOfCode.Days;

public class Day06 : Day<string[], int>
{
    protected override string[] Parse(string[] lines) => lines;

    private record Node
    {
        internal required int Id { get; init; }
        internal int? Depth { get; set; }
        internal HashSet<Node> Connections { get; init; } = [];
        internal bool AssignedGrid { get; set; } = false;
    }

    protected override int Part1(string[] input)
    {
        var nodes = new Dictionary<int, Node>();

        foreach (var line in input)
        {
            var from = int.Parse(line.Split("-")[0]);
            var tos = line.Split("-")[1].Split(",").Select(int.Parse).ToList();

            nodes.TryAdd(from, new Node
            {
                Id = from,
                Connections = []
            });

            foreach (var to in tos)
            {
                nodes.TryAdd(to, new Node
                {
                    Id = to
                });
            }

            var toNodes = nodes
                .Where(n => tos.Contains(n.Key))
                .Select(n => n.Value)
                .ToList();
            
            nodes[from].Connections.UnionWith(toNodes);

            foreach (var toNode in toNodes)
            {
                toNode.Connections.Add(nodes[from]);
            }
        }

        var nodesToCheck = nodes
            .Where(n => n.Value.Connections.Count < 4)
            .Select(n => n.Value)
            .ToHashSet();

        var depth = 0;

        while (nodesToCheck.Count > 0)
        {
            var outerNodes = nodes.Where(n => nodesToCheck.Contains(n.Value)).ToList();
            var neighbours = new HashSet<Node>();
            
            foreach (var node in outerNodes)
            {
                neighbours.UnionWith(AssignDepth(node.Value, depth));
            }

            nodesToCheck = neighbours;
            depth++;
        }

        var result = nodes.OrderByDescending(x => x.Value.Depth).ToList();

        return result[0].Key;
    }

    private static HashSet<Node> AssignDepth(Node currentNode, int depth)
    {
        if (currentNode.Depth != null)
            return [];

        currentNode.Depth = depth;

        return currentNode.Connections;
    }

    protected override int Part2(string[] input)
    {
        var nodes = new Dictionary<int, Node>();

        foreach (var line in input)
        {
            var from = int.Parse(line.Split("-")[0]);
            var tos = line.Split("-")[1].Split(",").Select(int.Parse).ToList();

            nodes.TryAdd(from, new Node
            {
                Id = from,
                Connections = []
            });

            foreach (var to in tos)
            {
                nodes.TryAdd(to, new Node
                {
                    Id = to
                });
            }

            var toNodes = nodes
                .Where(n => tos.Contains(n.Key))
                .Select(n => n.Value)
                .ToList();
            
            nodes[from].Connections.UnionWith(toNodes);

            foreach (var toNode in toNodes)
            {
                toNode.Connections.Add(nodes[from]);
            }
        }

        var nodesToCheck = nodes
            .Where(n => n.Value.Connections.Count < 4)
            .Select(n => n.Value)
            .ToHashSet();

        var depth = 0;

        while (nodesToCheck.Count > 0)
        {
            var outerNodes = nodes.Where(n => nodesToCheck.Contains(n.Value)).ToList();
            var neighbours = new HashSet<Node>();
            
            foreach (var node in outerNodes)
            {
                neighbours.UnionWith(AssignDepth(node.Value, depth));
            }

            nodesToCheck = neighbours;
            depth++;
        }

        var result = nodes.OrderByDescending(x => x.Value.Depth).ToList();

        List<List<Node?>> nodeGrid = [[null]];
        depth = 0;

        while (nodeGrid[depth][depth] == null)
        {
            if (depth == 0)
            {
                var startNode = nodes.First(n => n.Value.Connections.Count == 2).Value;
                AssignGrid(nodeGrid, startNode, 0, 0, "east");
            }
            else
            {
                var edgeNode = nodeGrid[depth - 1][depth];
                var edgeNode2 = nodeGrid[depth - 1][depth + 1];

                if (edgeNode == null || edgeNode2 == null)
                    break;

                var cornerNode = edgeNode.Connections.FirstOrDefault(c => !c.AssignedGrid);
                var followingNode = cornerNode?.Connections.FirstOrDefault(c => edgeNode2.Connections.Any(n => n.Id == c.Id));
                var ignoreNode = cornerNode?.Connections.FirstOrDefault(c => !c.AssignedGrid && c != followingNode);

                if (cornerNode == null || followingNode == null || ignoreNode == null)
                {
                    nodeGrid[depth][depth] = cornerNode;
                    break;
                }
                
                AssignGrid(nodeGrid, cornerNode, depth, depth, "east", ignoreNode);
            }

            depth++;
        }

        var node1Coords = GetCoords(nodeGrid, 1);
        var node2Coords = GetCoords(nodeGrid, 2);
        var node2026Coords = GetCoords(nodeGrid, 2026);

        var diff = (node2026Coords.x - node1Coords.x, node2026Coords.y - node1Coords.y);
        var originalNode1Coords = (47, 30);
        
        var coords = (
            node1Coords.x > node2Coords.x
                ? originalNode1Coords.Item1 + diff.Item1
                : originalNode1Coords.Item1 - diff.Item1,
            node1Coords.y > node2Coords.y
                ? originalNode1Coords.Item2 - diff.Item2
                : originalNode1Coords.Item2 + diff.Item2
        );

        Console.WriteLine($"{coords.Item1},{coords.Item2}");
        return 0;
    }

    private static void AssignGrid(List<List<Node?>> grid, Node currentNode, int row, int col, string direction, Node? ignore = null)
    {
        while (grid.Count <= row)
            grid.Add([]);

        while (grid[row].Count <= col)
            grid[row].Add(null);
        
        grid[row][col] = currentNode;
        currentNode.AssignedGrid = true;

        var nextDirection = direction;
        switch (direction)
        {
            case "north":
                row--;
                nextDirection = "east";
                break;
            case "east":
                col++;
                nextDirection = "south";
                break;
            case "south":
                row++;
                nextDirection = "west";
                break;
            case "west":
                col--;
                nextDirection = "north";
                break;
        }

        var neighbours = currentNode.Connections
            .Where(c => !c.AssignedGrid && c.Depth == currentNode.Depth && c != ignore)
            .ToList();

        if (neighbours.Count == 0)
            return;

        var nextNode = neighbours[0];

        if (nextNode.Connections.Count == 2 || nextNode.Connections.Where(c => c.AssignedGrid).ToList().Count == 3)
        {
            AssignGrid(grid, nextNode, row, col, nextDirection);
        }
        else
        {
            AssignGrid(grid, nextNode, row, col, direction);
        }
    }

    private static (int x, int y) GetCoords(List<List<Node?>> grid, int node)
    {
        for (var x = 0; x < grid.Count; x++)
        {
            for (var y = 0; y < grid.Count; y++)
            {
                if (grid[x][y]!.Id == node)
                {
                    return (x, y);
                }
            }
        }

        return (0, 0);
    }
}
