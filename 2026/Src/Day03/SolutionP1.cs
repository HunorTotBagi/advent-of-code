using System.Numerics;

namespace Src.Day03;

public class SolutionP1
{
    public static int Calculate(string filePath)
    {
        var matrix = ReadFile(filePath);

        var count = 0;

        for (var i = 0; i < matrix.Count; i++)
        {
            for(var j =0;j < matrix[0].Count; j++)
            {
                if (matrix[i][j] == '#')
                {
                    count += CountedSquares(filePath, i, j);
                }
            }
        }
    }

    public static int CountedSquares(string filePath, int i, int j)
    {
        var matrix = ReadFile(filePath);

        for (var x = i; x < matrix.Count; i++)
        {
            if 
        }


        return 5;
    }


    public static List<List<char>> ReadFile(string filePath)
    {
        return File.ReadAllLines(filePath)
            .Select(line => line.ToList())
            .ToList();
    }
}