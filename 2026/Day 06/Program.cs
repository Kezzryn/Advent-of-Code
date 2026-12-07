using Day_06;

try
{
    const string PUZZLE_INPUT = "PuzzleInput.txt";
    string[] puzzleInput = File.ReadAllLines(PUZZLE_INPUT);

    LightGrid airfieldLights = new(puzzleInput);

    int part1Answer = airfieldLights.CenterLight();
    string part2Answer = airfieldLights.OrientLights();

    Console.WriteLine($"Part 1: {part1Answer}");
    Console.WriteLine($"Part 2: {part2Answer}");
}
catch (Exception e)
{
    Console.WriteLine(e);
}