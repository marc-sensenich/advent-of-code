namespace AdventOfCode.Tests;

public class DayTwpRunner_Should
{

    [Fact]
    public void CalculateDistance_BetweenSame_ReturnSix()
    {
        var DayTwoRunner = new AdventOfCode.DayTwoRunner();
        int expected = 6;
        int result = DayTwoRunner.CalculateDistance('g', 'g');
        Assert.Equal(result, expected);
    }

    [Fact]
    public void CalculateDistance_ToLater_ReturnProperDistance()
    {
        var DayTwoRunner = new AdventOfCode.DayTwoRunner();
        int expected = 3;
        int result = DayTwoRunner.CalculateDistance('r', 'g');
        Assert.Equal(result, expected);
    }

    [Fact]
    public void CalculateDistance_ToEarlier_ReturnProperDistance()
    {
        var DayTwoRunner = new AdventOfCode.DayTwoRunner();
        int expected = 4;
        int result = DayTwoRunner.CalculateDistance('g', 'o');
        Assert.Equal(result, expected);
    }

    
    [Fact]
    public void SolvePartOne_ExampleOne()
    {
        var DayTwoRunner = new AdventOfCode.DayTwoRunner();
        int expected = 11;
        int result = DayTwoRunner.SolvePartOne("roygbv");
        Assert.Equal(result, expected);
    }

    [Fact]
    public void SolvePartOne_ExampleTwo()
    {
        var DayTwoRunner = new AdventOfCode.DayTwoRunner();
        int expected = 30;
        int result = DayTwoRunner.SolvePartOne("vbgyor");
        Assert.Equal(result, expected);
    }

    [Fact]
    public void SolvePartOne_ExampleThree()
    {
        var DayTwoRunner = new AdventOfCode.DayTwoRunner();
        int expected = 35;
        int result = DayTwoRunner.SolvePartOne("vvvvvv");
        Assert.Equal(result, expected);
    }

    [Fact]
    public void RearrangeProgram_ExampleOne()
    {
        var DayTwoRunner = new AdventOfCode.DayTwoRunner();
        var expected = "rrbbyy";
        var result = DayTwoRunner.RearrangeProgram("rybryb");
        Assert.Equal(result, expected);
    }

    [Fact]
    public void RearrangeProgram_ExampleTwo()
    {
        var DayTwoRunner = new AdventOfCode.DayTwoRunner();
        var expected = "rvvvbg";
        var result = DayTwoRunner.RearrangeProgram("vrvbvg");
        Assert.Equal(result, expected);
    }

    [Fact]
    public void RearrangeProgram_ExampleThree()
    {
        var DayTwoRunner = new AdventOfCode.DayTwoRunner();
        var expected = "rvgyyyoooo";
        var result = DayTwoRunner.RearrangeProgram("groovyyoyo");
        Assert.Equal(result, expected);
    }

    [Fact]
    public void RearrangeProgram_ExampleFour()
    {
        var DayTwoRunner = new AdventOfCode.DayTwoRunner();
        var expected = "rrrvvvbbbgggyyyooo";
        var result = DayTwoRunner.RearrangeProgram("roygbvroygbvroygbv");
        Assert.Equal(result, expected);
    }

    [Fact]
    public void SolvePartTwo_ExampleOne()
    {
        var DayTwoRunner = new AdventOfCode.DayTwoRunner();
        int expected = 32;
        int result = DayTwoRunner.SolvePartTwo("rybryb");
        Assert.Equal(result, expected);
    }

    [Fact]
    public void SolvePartTwo_ExampleTwo()
    {
        var DayTwoRunner = new AdventOfCode.DayTwoRunner();
        int expected = 33;
        int result = DayTwoRunner.SolvePartTwo("vrvbvg");
        Assert.Equal(result, expected);
    }

    [Fact]
    public void SolvePartTwo_ExampleThree()
    {
        var DayTwoRunner = new AdventOfCode.DayTwoRunner();
        int expected = 55;
        int result = DayTwoRunner.SolvePartTwo("groovyyoyo");
        Assert.Equal(result, expected);
    }

    [Fact]
    public void SolvePartTwo_ExampleFour()
    {
        var DayTwoRunner = new AdventOfCode.DayTwoRunner();
        int expected = 103;
        int result = DayTwoRunner.SolvePartTwo("roygbvroygbvroygbv");
        Assert.Equal(result, expected);
    }
}
