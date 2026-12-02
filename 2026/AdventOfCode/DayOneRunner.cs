namespace AdventOfCode;

public class DayOneRunner : IDayRunner
{
    public enum Thing
    {
        ContraptionsGizmosApparatuses,
        ThingamabobsThingamajigsScrews,
    }

    public RunnerResult Run(string rawInput)
    {
        var result = new RunnerResult{};

        var input = ParseInput(rawInput);
        result.PartOneAnswer = Solve(input, Thing.ContraptionsGizmosApparatuses);
        result.PartTwoAnswer = Solve(input, Thing.ThingamabobsThingamajigsScrews);

        return result;
    }

    public static int Solve(List<int> input, Thing thing)
    {
        var containerIds = new Dictionary<int, int>();

        input.ForEach(
            n => {
                if (containerIds.TryGetValue(n, out int id))
                {
                    containerIds[n] += 1;
                }
                else
                {
                    containerIds[n] = 1;
                }
            }
        );

        var orderedContainerIds = thing switch
        {
            Thing.ContraptionsGizmosApparatuses => containerIds.OrderByDescending(id => id.Value),
            _ => containerIds.OrderBy(id => id.Value),
        };

        return orderedContainerIds.Take(3).Select(id => id.Key).Aggregate(1, (acc, n) => acc * n);
    }

    public static List<int> ParseInput(string input)
    {
        
        List<int> result = [];
        foreach (var line in input.EnumerateLines())
        {
            if (int.TryParse(line, out int parseResult))
            {
                result.Add(parseResult);
            }
        }

        return result;
    }
}
