using FluentAssertions;

namespace Tests;

public class Day03Tests
{
    private readonly string _testData01 =
        AppDomain.CurrentDomain.BaseDirectory + "../../../../Src/Day03/testData01.txt";

    [Fact]
    public void ReadFileTest()
    {
        var expected = new List<List<char>>
        {
            new() { '#', '.', '.', '.', '#' },
            new() { '.', '.', '.', '.', '.' },
            new() { '.', '.', '.', '.', '.' },
            new() { '.', '.', '.', '.', '.' },
            new() { '#', '.', '.', '.', '#' },
        };

        var result = Src.Day03.SolutionP1.ReadFile(_testData01);

        result.Should().BeEquivalentTo(expected, options => options.WithStrictOrdering());
    }
}