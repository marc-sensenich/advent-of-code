namespace AdventOfCode;

// System.CommandLine usage adapted from 
// https://learn.microsoft.com/en-us/dotnet/standard/commandline/get-started-tutorial
using System.CommandLine;

class Program
{
    static int Main(string[] args)
    {
        var runners = new List<IDayRunner>
        {
            new DayOneRunner(),
            new DayTwoRunner(),
        };

        Argument<int> dayToRunArg = new("dayToRun")
        {
            Description = "The day of Advent of Code to run the solution for",
        };
        
        dayToRunArg.AcceptOnlyFromAmong(Enumerable.Range(1, runners.Count).Select(i => i.ToString()).ToArray());

        Argument<FileInfo> fileArg = new("file")
        {
            Description = "The file to read for Advent of Code input"
        };

        RootCommand rootCommand = new("Advent of Code 2026");
        rootCommand.Arguments.Add(dayToRunArg);
        rootCommand.Arguments.Add(fileArg);

        rootCommand.SetAction(parseResult =>
        {
            FileInfo file = parseResult.GetValue(fileArg)!;
            int dayToRun = parseResult.GetValue(dayToRunArg)!;

            string rawInput = ReadFile(file);

            // `dayToRun - 1` due to the runners list being zero-based indexed and
            // the dayToRun input starting at `1`
            var runner = runners[dayToRun - 1];
            var result = runner.Run(rawInput);

            Console.WriteLine("Part one result: {0}", result.PartOneAnswer);
            Console.WriteLine("Part two result: {0}", result.PartTwoAnswer);
            return 0;
        });

        ParseResult parseResult = rootCommand.Parse(args);
        return parseResult.Invoke();
    }

    static string ReadFile(FileInfo file)
    {
        
        return File.ReadAllText(file.FullName);
    }
}
