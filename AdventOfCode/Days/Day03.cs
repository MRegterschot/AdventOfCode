namespace AdventOfCode.Days;

public class Day03 : Day<string[], int>
{
    protected override string[] Parse(string[] lines) => lines;

    protected override int Part1(string[] input)
    {
        int result = 0;

        int traverseWidth = input[0].Length;
        int traverseHeight = input.Length;
        
        for (int y = 0; y < traverseHeight; y++)
        {
            for (int x = 0; x < traverseWidth; x++)
            {
                if (input[y][x] == '#')
                {
                    // Check if square
                    result += CheckValidSquares(input, x, y);
                }
            }
        }

        return result;
    }

    private int CheckValidSquares(string[] input, int originX, int originY)
    {
        int result = 0;
        for (int y = originY + 1; y < input.Length; y++)
        {
            // Check down is correct
            if (input[y][originX] == '#')
            {
                int difference = y - originY;
                
                // Check down right
                if(originX + difference >= input[y].Length || input[y][originX + difference] != '#')
                    continue;
                
                // Check right
                if (originX + difference >= input[y].Length || input[originY][originX + difference] != '#')
                    continue;
                
                result++;
            }
        }

        return result;
    }

    protected override int Part2(string[] input)
    {
        int result = 0;

        int traverseWidth = input[0].Length;
        int traverseHeight = input.Length;
        
        for (int y = 0; y < traverseHeight; y++)
        {
            for (int x = 0; x < traverseWidth; x++)
            {
                if (input[y][x] == '#')
                {
                    // Check if square
                    result += CheckDiamonds(input, x, y);
                }
            }
        }

        return result;
    }

    public int CheckDiamonds(string[] input, int originX, int originY)
    {
        int result = 0;
        
        for (int y = originY + 1; y < input.Length; y++)
        {
            for (int x = originX; x < input[y].Length; x++)
            {
                if (input[y][x] == '#')
                {
                    int xDif = x - originX;
                    int yDif = y - originY;
                    
                    int newX = x - yDif;
                    int newY = y + xDif;

                    if (newY >= input.Length || newY < 0 || newX < 0 || newX >= input[newY].Length || input[newY][newX] != '#')
                        continue;

                    newX-= xDif;
                    newY-= yDif;
                    
                    if (newY < 0 || newX < 0 || newY >= input.Length || newX >= input[newY].Length || input[newY][newX] != '#')
                        continue;

                    result++;
                }

            }
        }

        return result;
    }
}
