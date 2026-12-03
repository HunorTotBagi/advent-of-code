using FluentAssertions;

namespace Tests;

public class Day02Tests
{
    [Theory]
    [InlineData('r', 'o', 1)]
    [InlineData('o', 'b', 3)]
    [InlineData('b', 'b', 6)]
    [InlineData('b', 'v', 1)]
    [InlineData('v', 'b', 5)]
    public void ReadData(char first, char second, int expected)
    {
        // Arrange

        // Act
        var result = Src.Day02.SolutionP1.GetDistance(first, second);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("testData1.txt", 16)]
    [InlineData("testData2.txt", 11)]
    [InlineData("testData3.txt", 30)]
    [InlineData("testData4.txt", 35)]
    public void Calculate1(string fileName, int expected)
    {
        var path = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"../../../../Src/Day02",fileName));

        var result = Src.Day02.SolutionP1.Calculate(path);

        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("testData5.txt", 32)]
    [InlineData("testData6.txt", 33)]
    [InlineData("testData7.txt", 55)]
    [InlineData("testData8.txt", 103)]
    public void Calculate2(string fileName, int expected)
    {
        var path = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../../../Src/Day02", fileName));

        var result = Src.Day02.SolutionP2.Calculate(path);

        result.Should().Be(expected);
    }
}
