try
{
    const string PUZZLE_INPUT = "PuzzleInput.txt";
    List<int> puzzleInput = [.. File.ReadAllLines(PUZZLE_INPUT).Select(int.Parse)];

    int part1Answer = puzzleInput.GroupBy(x => x).OrderByDescending(x => x.Count()).Take(3).Select(x => x.FirstOrDefault()).Aggregate((x, y) => x * y);
    int part2Answer = puzzleInput.GroupBy(x => x).OrderBy(x => x.Count()).Take(3).Select(x => x.FirstOrDefault()).Aggregate((x, y) => x * y);

    Console.WriteLine($"Part 1: The product of the IDs for contraptions, gizmos, and apparatuses is {part1Answer}.");
    Console.WriteLine($"Part 2: The product of the IDs for thingamabobs, thingamajigs, and screws is {part2Answer}.");
}
catch (Exception e)
{
    Console.WriteLine(e);
}