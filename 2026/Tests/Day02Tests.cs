using FluentAssertions;

namespace Tests;

public class Day02Tests
{
    private readonly string _testData1 = AppDomain.CurrentDomain.BaseDirectory + "../../../../Src/Day02/testData1.txt";
    private readonly string _testData2 = AppDomain.CurrentDomain.BaseDirectory + "../../../../Src/Day02/testData2.txt";
    private readonly string _testData3 = AppDomain.CurrentDomain.BaseDirectory + "../../../../Src/Day02/testData3.txt";
    private readonly string _testData4 = AppDomain.CurrentDomain.BaseDirectory + "../../../../Src/Day02/testData4.txt";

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

    [Fact]
    public void Calculate1()
    {
        // Arrange
        var expected = 16;

        // Act
        var result = Src.Day02.SolutionP1.Calculate(_testData1);

        // Assert
        result.Should().Be(expected);
    }


    [Fact]
    public void Calculate2()
    {
        // Arrange
        var expected = 11;

        // Act
        var result = Src.Day02.SolutionP1.Calculate(_testData2);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void Calculate3()
    {
        // Arrange
        var expected = 30;

        // Act
        var result = Src.Day02.SolutionP1.Calculate(_testData3);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void Calculate4()
    {
        // Arrange
        var expected = 35;

        // Act
        var result = Src.Day02.SolutionP1.Calculate(_testData4);

        // Assert
        result.Should().Be(expected);
    }

}
