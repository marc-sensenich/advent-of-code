// System.CommandLine usage adapted from 
// https://learn.microsoft.com/en-us/dotnet/standard/commandline/get-started-tutorial
using System.CommandLine;

class RunResult
{
    public int DayOneAnswer { get; set; }
    public int DayTwoAnswer { get; set; }
}

class Program
{
    static int Main(string[] args)
    {
        Argument<FileInfo> fileArg = new("file")
        {
            Description = "The file to read for Advent of Code input"
        };

        RootCommand rootCommand = new("Advent of Code 2026");
        rootCommand.Arguments.Add(fileArg);

        rootCommand.SetAction(parseResult =>
        {
            FileInfo file = parseResult.GetValue(fileArg)!;
            var result = DayOne.Run(file);
            Console.WriteLine("Part one result: {0}", result.DayOneAnswer);
            Console.WriteLine("Part two result: {0}", result.DayTwoAnswer);
            return 0;
        });

        ParseResult parseResult = rootCommand.Parse(args);
        return parseResult.Invoke();
    }
}
