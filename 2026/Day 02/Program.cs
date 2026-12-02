using System.Text;

try
{
    const string PUZZLE_INPUT = "PuzzleInput.txt";
    string puzzleInput = File.ReadAllText(PUZZLE_INPUT);

    static int GetDistance(string robotProgram)
    {
        const char START_POS = 'r';
        const string WAYPOINTS = "roygbv"; //path is roygbv repeating 
        Dictionary<(char, char), int> distanceTable = [];

        for (int start = 0; start < WAYPOINTS.Length; start++)
        {
            for (int end = start; end < WAYPOINTS.Length; end++)
            {
                char s = WAYPOINTS[start];
                char e = WAYPOINTS[end];
                int dist = s == e ? 6 : end - start;
                distanceTable.Add((s, e), dist);
                if (s != e) distanceTable.Add((e, s), 6 - dist);
            }
        }

        return distanceTable[(START_POS, robotProgram[0])] // first step.
            + robotProgram.Where((e, i) => i < robotProgram.Length - 1).Select((e, i) => distanceTable[(e, robotProgram[i + 1])]).Sum();
    }

    const string LONG_WAYPOINT_ORDER = "rvbgyo"; //longest paths. 

    StringBuilder shuffledPuzzleInput = new();
    foreach (char c in LONG_WAYPOINT_ORDER)
    {
        shuffledPuzzleInput.Append(c, puzzleInput.Count(x => x == c));
    }

    int part1Answer = GetDistance(puzzleInput);
    int part2Answer = GetDistance(shuffledPuzzleInput.ToString());

    Console.WriteLine($"Part 1: The program makes the robot travel {part1Answer} steps.");
    Console.WriteLine($"Part 2: Rearrangng the program can make the robot travel {part2Answer} steps.");
}
catch (Exception e)
{
    Console.WriteLine(e);
}