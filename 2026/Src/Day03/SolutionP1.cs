namespace Src.Day03;

public class SolutionP1
{
    public static int Calculate(string filePath)
    {
        var numberOfSquares = 0;
        var matrix = ReadFile(filePath);

        for (var i = 0; i < matrix.Count - 1; i++)
            for(var j =0;j < matrix[0].Count - 1; j++)
                if (matrix[i][j] == '#')
                    numberOfSquares += CountSquares(matrix, i, j);

        return numberOfSquares;
    }

    public static int CountSquares(List<List<char>> matrix, int x, int y)
    {
        var squareCount = 0;

        for (var i = y + 1; i < matrix[0].Count(); i++)
        {
            if (matrix[x][i] == '#')
            {
                var distance = i - y;

                if (x + distance < matrix.Count && matrix[x + distance][y] == '#' && matrix[x + distance][i] == '#')
                    squareCount++;
            }
        }

        return squareCount;
    }


    public static List<List<char>> ReadFile(string filePath)
    {
        return File.ReadAllLines(filePath)
            .Select(line => line.ToList())
            .ToList();
    }
}