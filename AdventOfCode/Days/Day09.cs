namespace AdventOfCode.Days;

public class Day09 : Day<string[], long>
{
    protected override string[] Parse(string[] lines) => lines;
    private char[,] Grid;
    
    protected override long Part1(string[] input)
    {
        FillGrid(input);

        bool somethingSolved = false;

        PrintGrid();
        
        do
        {
            somethingSolved = false;
            for (int x = 0; x < Grid.GetLength(0); x++)
            {
                for (int y = 0; y < Grid.GetLength(1); y++)
                {
                    if (Grid[y,x] == '.' && AttemptSolvePosAssured(y, x))
                        somethingSolved = true;
                }
            }
            
        } while (somethingSolved);
        
        PrintGrid();
        
        return CalculateCost();
    }

    private bool AttemptSolvePosAssured(int y, int x)
    {
        List<char> candidates = GetCandidates(y, x).ToList();
        if (candidates.Count == 1)
            Grid[y, x] = candidates[0];

        return candidates.Count == 1;
    }

    private void FillGrid(string[] input)
    {
        Grid = new char[input.Length,input[0].Length];

        for (int x = 0; x < input.Length; x++)
        {
            for (int y = 0; y < input[x].Length; y++)
            {
                Grid[x, y] = input[x][y];
            }
        }
    }

    private long CalculateCost()
    {
        Dictionary<char, int> baseValues = new Dictionary<char, int>
        {
            {'|',2},
            {'-',3},
            {'F',5},
            {'7',7},
            {'L',11},
            {'J',13},
        };

        long cost = 0;
        
        for (int x = 0; x < Grid.GetLength(0); x++)
        {
            for (int y = 0; y < Grid.GetLength(1); y++)
            {
                char character = Grid[y, x];
                baseValues.TryGetValue(character, out int baseValue);
                long posFactor = 1 + y + (x * 1000);
                cost += baseValue * posFactor;
            }
        }

        return cost;
    }
    Dictionary<string, int> boardStateCounts = new ();
    

    private void PrintCharCounts()
    { 
        Dictionary<char, int> charCounts = new ();
        string fullString = "";
        for (int x = 0; x < Grid.GetLength(0); x++)
        {
            for (int y = 0; y < Grid.GetLength(1); y++)
            {
                charCounts.TryAdd(Grid[y, x], 0);
                charCounts[Grid[y, x]]++;
                fullString += Grid[y, x];
            }
        }

        boardStateCounts.TryAdd(fullString, 0);
        boardStateCounts[fullString]++;

        string result = "";
        foreach (var key in charCounts.Keys)
        {
            result += $"{key}: {charCounts[key]} | ";
        }
        Console.WriteLine(result);

        Console.WriteLine($" Unique states {boardStateCounts.Count} ");
    }
    
    private void PrintGrid()
    {
        for (int x = 0; x < Grid.GetLength(0); x++)
        {
            Console.Write("\n");
            for (int y = 0; y < Grid.GetLength(1); y++)
            {
                Console.Write(Grid[x,y]);
            }
        }
        Console.Write("\n");
        
    }

    private struct Guess
    {
        public int X;
        public int Y;
        public Stack<char> Candidates;
        public char[,] BoardState;
    }

    protected override long Part2(string[] input)
    {
        FillGrid(input);
        bool somethingSolved = false;
        do
        {
            somethingSolved = false;
            for (int x = 0; x < Grid.GetLength(0); x++)
            {
                for (int y = 0; y < Grid.GetLength(1); y++)
                {
                    if (Grid[y, x] == '.' && AttemptSolvePosAssured(y, x))
                        somethingSolved = true;
                }
            }

        } while (somethingSolved);
        do{
            for (int x = 0; x < Grid.GetLength(0); x++)
            {
                for (int y = 0; y < Grid.GetLength(1); y++)
                {
                    if (Grid[y, x] == '.')
                    {
                        int curX = x, curY = y;

                        bool wrong = false;
                        while (true)
                        {
                            Stack<char> candidates = new Stack<char>(GetCandidates(curY, curX));

                            if (candidates.Count > 1)
                            {
                                Guess newGuess = new Guess
                                {
                                    X = curX,
                                    Y = curY,
                                    BoardState = Grid.Clone() as char[,],
                                    Candidates = candidates
                                };
                                guesses.Push(newGuess);
                                Grid[curY, curX] = newGuess.Candidates.Pop();
                            }
                            else if (candidates.Count == 1)
                            {
                                Grid[curY, curX] = candidates.Pop();
                                TrySolveArroundPoint(curX, curY);
                            }
                            else
                            {
                                wrong = true;
                            }

                            if (wrong)
                            {
                                wrong = false;

                                Guess? prevGuess = null;
                                while (prevGuess == null)
                                {
                                    if (guesses.Count != 0)
                                    {
                                        prevGuess = guesses.Pop();
                                        if (prevGuess.Value.Candidates.Count == 0)
                                            prevGuess = null;
                                    }
                                    else
                                    {
                                        wrong = true;
                                        break;
                                    }
                                }

                                if (wrong || prevGuess == null)
                                    break;
                                Grid = prevGuess.Value.BoardState;
                                curX = prevGuess.Value.X;
                                curY = prevGuess.Value.Y;
                                Grid[curY, curX] = prevGuess.Value.Candidates.Pop();
                                guesses.Push(prevGuess.Value);
                            }
                        }
                    }
                }
            }
            PrintCharCounts();
            int dotCount = GetDotCount();
            if (dotCount > 0)
            {
                Guess? prevGuess = null;
                while (prevGuess == null)
                {
                    if (guesses.Count != 0)
                    {
                        prevGuess = guesses.Pop();
                        if (prevGuess.Value.Candidates.Count == 0)
                            prevGuess = null;
                    }
                    else
                        break;
                }

                if (prevGuess != null)
                {

                    Grid = prevGuess.Value.BoardState;
                    guesses.Push(prevGuess.Value);
                }
            }
        }while(GetDotCount() > 0);
        PrintGrid();
        
        return CalculateCost();
    }

    private int GetDotCount()
    {
        int count = 0;
        for (int x = 0; x < Grid.GetLength(0); x++)
        {
            for (int y = 0; y < Grid.GetLength(0); y++)
            {
                if (Grid[y, x] == '.')
                    count++;
            }
        }

        return count;
    }

    private Stack<Guess> guesses = new ();
    private void TrySolveArroundPoint(int x, int y)
    {
        (int, int) left = (x - 1, y);
        (int, int) up = (x, y - 1);
        (int, int) right = (x + 1, y);
        (int, int) down = (x, y + 1);

        List<char> leftCandids = GetCandidates(left.Item2, left.Item1).ToList();
        List<char> upCandids = GetCandidates(up.Item2, up.Item1).ToList();
        List<char> rightCandids = GetCandidates(right.Item2, right.Item1).ToList();
        List<char> downCandids = GetCandidates(down.Item2, down.Item1).ToList();

        if (leftCandids.Count == 1)
            Grid[left.Item2, left.Item1] = leftCandids[0];
        if (upCandids.Count == 1)
            Grid[up.Item2, up.Item1] = upCandids[0];
        if (rightCandids.Count == 1)
            Grid[right.Item2, right.Item1] = rightCandids[0];
        if (downCandids.Count == 1)
            Grid[down.Item2, down.Item1] = downCandids[0];
    }

    private void RemoveLoopingCandidates(HashSet<char> candidates, int charY, int charX)
    {
        bool isSolved = true;
        for (int x = 0; x < Grid.GetLength(0); x++)
        {
            for (int y = 0; y < Grid.GetLength(1); y++)
            {
                if (Grid[y, x] == '.' && !(x == charX && y == charY))
                {
                    isSolved = false;
                    break;
                }
            }

            if (!isSolved)
                break;
        }

        if (isSolved)
            return;

        foreach (var candidate in candidates.ToArray())
        {
            List<(int, int)> visited = new();
            (int, int) curIndex = (charY, charX);
            Grid[charY, charX] = candidate;
            (int, int) left;
            (int, int) right;
            (int, int) down;
            (int, int) up;
            
            while (true)
            {
                bool continuing = true;
                char curItem = Grid[curIndex.Item1, curIndex.Item2];
                
                left = (curIndex.Item1, curIndex.Item2 - 1);
                right = (curIndex.Item1, curIndex.Item2 + 1);
                up = (curIndex.Item1 - 1, curIndex.Item2);
                down = (curIndex.Item1 + 1, curIndex.Item2);
                
                switch (curItem)
                {
                    case '.':
                        continuing = false;
                        break;
                    case '-':
                        if (!visited.Contains(left)) curIndex = left;
                        else if(!visited.Contains(right)) curIndex = right;
                        else
                        {
                            candidates.Remove(candidate);
                            continuing = false;
                        }
                        break;
                    case '|':
                        if (!visited.Contains(up)) curIndex = up;
                        else if(!visited.Contains(down)) curIndex = down;
                        else
                        {
                            candidates.Remove(candidate);
                            continuing = false;
                        }
                        break;
                    case '7':
                        if (!visited.Contains(left)) curIndex = left;
                        else if(!visited.Contains(down)) curIndex = down;
                        else
                        {
                            candidates.Remove(candidate);
                            continuing = false;
                        }
                        break;
                    case 'L':
                        if (!visited.Contains(up)) curIndex = up;
                        else if(!visited.Contains(right)) curIndex = right;
                        else
                        {
                            candidates.Remove(candidate);
                            continuing = false;
                        }
                        break;
                    case 'F':
                        if (!visited.Contains(right)) curIndex = right;
                        else if(!visited.Contains(down)) curIndex = down;
                        else
                        {
                            candidates.Remove(candidate);
                            continuing = false;
                        }
                        break;
                    case 'J':
                        if (!visited.Contains(left)) curIndex = left;
                        else if(!visited.Contains(up)) curIndex = up;
                        else
                        {
                            candidates.Remove(candidate);
                            continuing = false;
                        }
                        break;
                }
                
                visited.Add(curIndex);

                if (!continuing)
                    break;

            } 
            Grid[charY, charX] = '.';
        }
        // now remove all looping
    }
    
    private HashSet<char> GetCandidates(int y, int x)
    {
        if (x < 0 || y < 0 || x >= Grid.GetLength(0) || y >= Grid.GetLength(1) || Grid[y, x] != '.')
            return new HashSet<char>();
        
        HashSet<char> candidates = new HashSet<char>();

        char[] upMusts = ['|', 'F', '7'];
        char[] rightMusts = ['-', 'J', '7'];
        char[] downMusts = ['|', 'J', 'L'];
        char[] leftMusts = ['F', '-', 'L'];
        
        bool mustGoUp = y-1 >= 0 && upMusts.Contains(Grid[y-1,x]);
        bool mustGoDown = y+1 < Grid.GetLength(1) && downMusts.Contains(Grid[y+1,x]);
        bool mustGoLeft = x-1 >= 0 && leftMusts.Contains(Grid[y,x-1]);
        bool mustGoRight = x+1 < Grid.GetLength(0) && rightMusts.Contains(Grid[y,x+1]);;

        bool canGoUp = mustGoUp || (y-1 >= 0 && Grid[y-1,x] == '.');
        bool canGoDown = mustGoDown || (y+1 < Grid.GetLength(1) && Grid[y+1,x] == '.');
        bool canGoLeft = mustGoLeft || (x-1 >= 0 && Grid[y,x-1] == '.');
        bool canGoRight = mustGoRight || (x+1 < Grid.GetLength(0) && Grid[y,x+1] == '.');

        if(mustGoUp && mustGoDown && !mustGoLeft && !mustGoRight)
            candidates.Add('|');
        if(mustGoUp && mustGoRight && !mustGoDown && !mustGoLeft)
            candidates.Add('L');
        if(mustGoUp && mustGoLeft && !mustGoRight && !mustGoDown)
            candidates.Add('J');
        if(mustGoRight && mustGoLeft && !mustGoUp && !mustGoDown)
            candidates.Add('-');
        if(mustGoRight && mustGoDown && !mustGoLeft && !mustGoUp)
            candidates.Add('F');
        if(mustGoLeft && mustGoDown && !mustGoRight && !mustGoUp)
            candidates.Add('7');
        
        RemoveLoopingCandidates(candidates, y, x);
        if (candidates.Count == 1)
            return candidates;

        if(canGoUp && canGoDown && !canGoLeft && !canGoRight)
            candidates.Add('|');
        if(canGoUp && !canGoDown && !canGoLeft && canGoRight)
            candidates.Add('L');
        if(canGoUp && !canGoDown && canGoLeft && !canGoRight)
            candidates.Add('J');
        if(!canGoUp && !canGoDown && canGoLeft && canGoRight)
            candidates.Add('-');
        if(!canGoUp && canGoDown && !canGoLeft && canGoRight)
            candidates.Add('F');
        if(!canGoUp && canGoDown && canGoLeft && !canGoRight)
            candidates.Add('7');
        
        RemoveLoopingCandidates(candidates, y, x);
        if (candidates.Count == 1)
            return candidates;
        
        if(canGoUp && canGoDown && !mustGoLeft && !mustGoRight)
            candidates.Add('|');
        if(canGoUp && canGoRight && !mustGoDown && !mustGoLeft)
            candidates.Add('L');
        if(canGoUp && canGoLeft && !mustGoRight && !mustGoDown)
            candidates.Add('J');
        if(canGoLeft && canGoRight && !mustGoUp && !mustGoDown)
            candidates.Add('-');
        if(canGoDown && canGoRight && !mustGoLeft && !mustGoUp)
            candidates.Add('F');
        if(canGoDown && canGoLeft && !mustGoUp && !mustGoRight)
            candidates.Add('7');
        
        RemoveLoopingCandidates(candidates, y, x);
        return candidates;
    }
}
