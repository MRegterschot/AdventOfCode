using System.Numerics;

namespace AdventOfCode.Days;

public class Node
{
    public int Id;
    public readonly List<int> CornerWeights = new();
    public readonly HashSet<Node> Siblings = new();
    public Vector2? Pos;
}

public class Day06 : Day<List<Node>, string>
{
    protected override List<Node> Parse(string[] lines) => ParseNodes(lines);

    private List<Node> ParseNodes(string[] lines)
    {
        Dictionary<int, Node> nodesDictionary = new();
        foreach (var line in lines)
        {
            List<string> split = line.Split('-').ToList();
            int ourNodeId = Convert.ToInt32(""+split[0]);
            split.RemoveAt(0);
            int[] otherNodeIds = split[0].Split(',').Select(i => Convert.ToInt32(i)).ToArray();

            if (!nodesDictionary.ContainsKey(ourNodeId))
                nodesDictionary.Add(ourNodeId, new Node {Id = ourNodeId});
            
            foreach (var otherId in otherNodeIds)
            {
                Node otherNode = nodesDictionary.ContainsKey(otherId) ? nodesDictionary[otherId] : new() { Id = otherId };
                Node ourNode = nodesDictionary[ourNodeId];
                nodesDictionary.TryAdd(otherId, otherNode);
                ourNode.Siblings.Add(otherNode);
                otherNode.Siblings.Add(ourNode);
            }
        }

        return nodesDictionary.Values.ToList();
    }
    
    protected override string Part1(List<Node> nodes)
    {
        foreach (var node in nodes)
        {
            int nodesLeftInDepth = 1;
            int nodesInNextDepth = 0;
            int curDepth = 0;
            Queue<Node> queue = new();
            HashSet<Node> visited = new();
            queue.Enqueue(node);

            while(queue.Any())
            {
                if (nodesLeftInDepth == 0)
                {
                    nodesLeftInDepth = nodesInNextDepth;
                    nodesInNextDepth = 0;
                    curDepth++;
                }
                nodesLeftInDepth--;
                
                var currentNode = queue.Dequeue();
                if(!visited.Add(currentNode))
                    continue;

                if (currentNode.Siblings.Count == 2)
                {
                    node.CornerWeights.Add(curDepth);

                    if (node.CornerWeights.Count == 4 && node.CornerWeights.All(x => node.CornerWeights.All(y => x == y)))
                        return node.Id.ToString();
                }

                foreach (var sibling in currentNode.Siblings)
                {
                    queue.Enqueue(sibling);
                    nodesInNextDepth++;
                }
            }
        }

        return "no center found";
    }
    
    private Dictionary<Node, int> Bfs(Node start)
    {
        var distances = new Dictionary<Node, int> { [start] = 0 };
        var queue = new Queue<Node>();
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var cur = queue.Dequeue();
            foreach (var s in cur.Siblings)
                if (distances.TryAdd(s, distances[cur] + 1))
                    queue.Enqueue(s);
        }
        return distances;
    }
    
    private Vector2 GetLocalCoordinates(List<Node> input, int lightId, Dictionary<Node, int> distancesFromOriginCorner, Dictionary<Node, int> distancesFromAdjacentCorner, int highestCoordinate)
    {
        Node light = input.First(node => node.Id == lightId);
        int distanceToOriginCorner = distancesFromOriginCorner[light];
        int distanceToAdjacentCorner = distancesFromAdjacentCorner[light];

        int localX = (distanceToOriginCorner - distanceToAdjacentCorner + highestCoordinate) / 2;
        int localY = distanceToOriginCorner - localX;
        return new Vector2(localX, localY);
    }
    
    protected override string Part2(List<Node> input)
    {
        int gridSideLength = (int)Math.Round(Math.Sqrt(input.Count));
        int highestCoordinate = gridSideLength - 1;

        List<Node> cornerNodes = input.Where(node => node.Siblings.Count == 2).ToList();

        Node originCorner = cornerNodes[0];
        Dictionary<Node,int> distancesFromOriginCorner = Bfs(originCorner);

        // Non oposing corner
        Node adjacentCorner = cornerNodes.First(corner => distancesFromOriginCorner[corner] == highestCoordinate);
        Dictionary<Node,int> distancesFromAdjacentCorner = Bfs(adjacentCorner);
        
        Vector2 localPositionOfLightOne = GetLocalCoordinates(input, 1, distancesFromOriginCorner, distancesFromAdjacentCorner, highestCoordinate);
        Vector2 localPositionOfLightTwo = GetLocalCoordinates(input, 2, distancesFromOriginCorner, distancesFromAdjacentCorner, highestCoordinate);
        Vector2 localPositionOfLightThree = GetLocalCoordinates(input, 3, distancesFromOriginCorner, distancesFromAdjacentCorner, highestCoordinate);
        Vector2 localPositionOfTargetLight = GetLocalCoordinates(input, 2026, distancesFromOriginCorner, distancesFromAdjacentCorner, highestCoordinate);

        Vector2 requiredPositionOfLightOne = new(47, 30);
        Vector2 requiredPositionOfLightTwo = new(29, 59);
        Vector2 requiredPositionOfLightThree = new(56, 35);

        // Try all 8 orientations: optionally swap the axes, and optionally mirror each axis
        foreach (bool swapAxes in new[] { false, true })
        foreach (int mirrorXFactor in new[] { 1, -1 })
        foreach (int mirrorYFactor in new[] { 1, -1 })
        {
            Vector2 ApplyOrientation(Vector2 localPosition)
            {
                Vector2 maybeSwapped = swapAxes
                    ? new(x: localPosition.Y, y: localPosition.X)
                    : localPosition;
                return new(maybeSwapped.X * mirrorXFactor, maybeSwapped.Y * mirrorYFactor);
            }

            // The shift needed to put light 1 on its required position
            Vector2 orientedLightOne = ApplyOrientation(localPositionOfLightOne);
            int translationX = (int)(requiredPositionOfLightOne.X - orientedLightOne.X);
            int translationY = (int)(requiredPositionOfLightOne.Y - orientedLightOne.Y);

            Vector2 orientedLightTwo = ApplyOrientation(localPositionOfLightTwo);
            Vector2 orientedLightThree = ApplyOrientation(localPositionOfLightThree);

            bool lightTwoMatches = new Vector2(orientedLightTwo.X + translationX, orientedLightTwo.Y + translationY).Equals(requiredPositionOfLightTwo);
            bool lightThreeMatches = new Vector2(orientedLightThree.X + translationX, orientedLightThree.Y + translationY).Equals(requiredPositionOfLightThree);

            if (lightTwoMatches && lightThreeMatches)
            {
                Vector2 orientedTargetLight = ApplyOrientation(localPositionOfTargetLight);
                return $"{orientedTargetLight.X + translationX},{orientedTargetLight.Y + translationY}";
            }
        }
        
        return "no position found";
    }
}
