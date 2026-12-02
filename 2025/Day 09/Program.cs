using BKH.Geometry;

try
{
    const string PUZZLE_INPUT = "PuzzleInput.txt";
    List<Point2D> puzzleInput = [.. File.ReadAllLines(PUZZLE_INPUT).Select(x => new Point2D([.. x.Split(',').Select(y => int.Parse(y))]))];

    long part1Answer = 0;

    for (int a = 0; a < puzzleInput.Count - 1; a++)
    {
        for (int b = a + 1; b < puzzleInput.Count; b++)
        {
            long area = (long)(Math.Abs(puzzleInput[a].X - puzzleInput[b].X) + 1) * (long)(Math.Abs(puzzleInput[a].Y - puzzleInput[b].Y) + 1);
            if (area > part1Answer) part1Answer = area;
        }
    }



    
    int part2Answer = 0;

    Console.WriteLine($"Part 1: {part1Answer}");
    Console.WriteLine($"Part 2: {part2Answer}");
}
catch (Exception e)
{
    Console.WriteLine(e);
}