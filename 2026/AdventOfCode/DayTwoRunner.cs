namespace AdventOfCode;

public class DayTwoRunner : IDayRunner
{
    public RunnerResult Run(string rawInput)
    {
        var result = new RunnerResult
        {
            PartOneAnswer = SolvePartOne(rawInput),
            PartTwoAnswer = SolvePartTwo(rawInput)
        };

        return result;
    }

    public static int SolvePartOne(string program)
    {
        char current = 'r';
        int distance = 0;

        Queue<char> programQueue = new(program);

        while(programQueue.TryDequeue(out char next))
        {
            distance += CalculateDistance(current, next);
            current = next;
        }

        return distance;
    }

    public static int SolvePartTwo(string program)
    {
        return SolvePartOne(RearrangeProgram(program));
    }

    public static int CalculateDistance(char a, char b)
    {
        const int INSTRUCTION_COUNT = 6;
        
        var aValue = PartOneInstructionValue(a);
        var bValue = PartOneInstructionValue(b);

        var distance = aValue < bValue ?
            bValue - aValue:
            INSTRUCTION_COUNT - aValue + bValue;

        return distance;
    }

    static int PartOneInstructionValue(char a)
    {
        return a switch
        {
            'r' => 1,
            'o' => 2,
            'y' => 3,
            'g' => 4,
            'b' => 5,
            'v' => 6,
            _ => 0
        };
    }

    public static string RearrangeProgram(string program)
    {
        char[] programArray = program.ToCharArray();
        Array.Sort(programArray, new PartTwoInstructionComparer());
        return string.Join("", programArray);
    }
}

public class PartTwoInstructionComparer : IComparer<char>
{
    public int Compare(char a, char b)
    {
        return InstructionValue(a).CompareTo(InstructionValue(b));
    }

    static int InstructionValue(char a)
    {
        // Least to most order for sorting is r, v, b, g, y, o
        return a switch
        {
            'r' => 1,
            'v' => 2,
            'b' => 3,
            'g' => 4,
            'y' => 5,
            'o' => 6,
            _ => 0
        };
    }
}
