namespace Src.Day01;

public class SolutionP1
{
    public static int Calculate(string filePath)
    {
        var result = 1;

        var numbers = ReadFile(filePath);

        var storage = new Dictionary<int, int>();

        foreach (var number in numbers)
        {
            if (storage.ContainsKey(number))
                storage[number]++;
            else
                storage[number] = 1;
        }

        var sorted = storage
            .OrderByDescending(pair => pair.Value)
            .ToList();

        var firstThreeKeys = sorted
                .Take(3)
                .Select(pair => pair.Key)
                .ToList();

        result = firstThreeKeys[0] * firstThreeKeys[1] * firstThreeKeys[2];
        return result;
    }


    public static List<int> ReadFile(string filePath)
    {
        var result = new List<int>();
        var lines = File.ReadAllLines(filePath);

        foreach (var line in lines)
            result.Add(int.Parse(line));

        return result;
    }
}