namespace AdventOfCode.Tests;

public class DayOneRunner_Should
{
    const string EXAMPLE_INPUT = """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
    """;

    static List<int> ExampleList()
    {
        return [57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76];
    }

    [Fact]
    public void ParseInput_EmptyInput_ReturnEmptyList()
    {
        var DayOneRunner = new AdventOfCode.DayOneRunner();
        List<int> expected = [];
        List<int> result = DayOneRunner.ParseInput("");
        Assert.Equal(result, expected);
    }

    [Fact]
    public void ParseInput_TestInput_ReturnPopulatedList()
    {
        var DayOneRunner = new AdventOfCode.DayOneRunner();
        List<int> result = DayOneRunner.ParseInput(EXAMPLE_INPUT);
        Assert.Equal(result, ExampleList());
    }

    [Fact]
    public void Solve_PartOne_ReturnExpectedAnswer()
    {
        var DayOneRunner = new AdventOfCode.DayOneRunner();
        int expected = 186276;
        int result = DayOneRunner.Solve(ExampleList(), DayOneRunner.Thing.ContraptionsGizmosApparatuses);
        Assert.Equal(result, expected);
    }

    [Fact]
    public void Solve_PartTwo_ReturnExpectedAnswer()
    {
        var DayOneRunner = new AdventOfCode.DayOneRunner();
        int expected = 193050;
        int result = DayOneRunner.Solve(ExampleList(), DayOneRunner.Thing.ThingamabobsThingamajigsScrews);
        Assert.Equal(result, expected);
    }
}
