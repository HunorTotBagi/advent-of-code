namespace Src.Day02;

public class SolutionP1
{
    public static int Calculate(string filePath)
    {
        var result = 0;
        var myPuzzle = ReadData(filePath);

        var realpuzzle = "r" + myPuzzle;

        for (var i = 0; i < realpuzzle.Length - 1; i++)
            result += GetDistance(realpuzzle[i], realpuzzle[i + 1]);

        return result;
    }

    public static int GetDistance(char first, char second)
    {
        if (first == second)
            return 6;

        var dictionary = new Dictionary<char, int>
        {
            {'r', 0 },
            {'o', 1 },
            {'y', 2 },
            {'g', 3 },
            {'b', 4 },
            {'v', 5 }
        };

        var x = dictionary[first];
        var y = dictionary[second];

        if (y < x)
            return y + 6 - x; 

        return y - x;
    }

    public static string ReadData(string filePath)
    {
        var line = File.ReadAllLines(filePath);

        return line[0];
    }
}