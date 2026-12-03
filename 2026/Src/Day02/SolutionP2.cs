namespace Src.Day02;

public class SolutionP2
{
    public static int Calculate(string filePath)
    {
        var result = 0;
        var myPuzzle = ReadData(filePath);

        var realpuzzle = "r" + Rearange(myPuzzle);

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

    public static string Rearange(string input)
    {
        var shuffeled = "";
        var red = CharCounterInAString(input, 'r');
        var orange = CharCounterInAString(input, 'o');
        var yellow = CharCounterInAString(input, 'y');
        var green = CharCounterInAString(input, 'g');
        var blue = CharCounterInAString(input, 'b');
        var violet = CharCounterInAString(input, 'v');

        for (var i = 0; i < red; i++)
            shuffeled += 'r';

        for (var i = 0; i < violet; i++)
            shuffeled += 'v';

        for (var i = 0; i < blue; i++)
            shuffeled += 'b';

        for (var i = 0; i < green; i++)
            shuffeled += 'g';

        for (var i = 0; i < yellow; i++)
            shuffeled += 'y';

        for (var i = 0; i < orange; i++)
            shuffeled += 'o';

        return shuffeled;
    }

    public static int CharCounterInAString(string input, char target)
    {
        var counter = 0;

        foreach (var c in input) 
            if (c == target)
                counter++;

        return counter;
    }
}