using FluentAssertions;

namespace Tests;

public class Day01Tests
{
    private readonly string _testData = AppDomain.CurrentDomain.BaseDirectory + "../../../../Src/Day01/testData.txt";

    [Fact]
    public void ReadData()
    {
        // Arrange
        var expected = new List<int>()
        {
            57,
            57,
            55,
            57,
            76,
            78,
            57,
            45,
            43,
            78,
            43,
            76,
            43,
            78,
            57,
            45,
            57,
            76,
            43,
            43,
            76
        };

        // Act
        var result = Src.Day01.SolutionP1.ReadFile(_testData);

        // Assert
        result.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void CalculateP1()
    {
        // Arrange
        var expected = 186276;

        // Act
        var result = Src.Day01.SolutionP1.Calculate(_testData);

        // Assert
        expected.Should().Be(result);
    }

    [Fact]
    public void CalculateP2()
    {
        // Arrange
        var expected = 193050;

        // Act
        var result = Src.Day01.SolutionP2.Calculate(_testData);

        // Assert
        expected.Should().Be(result);
    }

}
