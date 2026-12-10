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

    [Theory]
    [InlineData("testData01.txt", 1)]
    [InlineData("testData02.txt", 1)]
    [InlineData("testData03.txt", 1)]
    [InlineData("testData04.txt", 1)]
    [InlineData("testData05.txt", 2)]
    [InlineData("testData06.txt", 2)]
    [InlineData("testData07.txt", 2)]
    [InlineData("testData08.txt", 2)]
    [InlineData("testData09.txt", 5)]
    [InlineData("testData10.txt", 30)]
    public void Calculate2(string fileName, int expected)
    {
        var path = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../../../Src/Day03", fileName));

        var result = Src.Day03.SolutionP1.Calculate(path);

        result.Should().Be(expected);
    }
}