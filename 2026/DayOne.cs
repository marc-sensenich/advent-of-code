class DayOne
{
    enum Thing
    {
        ContraptionsGizmosApparatuses,
        ThingamabobsThingamajigsScrews,
    }

    public static RunResult Run(FileInfo file)
    {
        var result = new RunResult{};

        var input = ParseInput(file);
        result.DayOneAnswer = Solve(input, Thing.ContraptionsGizmosApparatuses);
        result.DayTwoAnswer = Solve(input, Thing.ThingamabobsThingamajigsScrews);

        return result;
    }

    static int Solve(List<int> input, Thing thing)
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

    static List<int> ParseInput(FileInfo file)
    {
        List<int> result = [];
        foreach (string line in File.ReadLines(file.FullName))
        {
            if (int.TryParse(line, out int parseResult))
            {
                result.Add(parseResult);
            }
        }

        return result;
    }
}
