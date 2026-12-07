using AOC_2026_Day_06;

try
{
    const string PUZZLE_INPUT = "PuzzleInput.txt";
    string[] puzzleInput = File.ReadAllLines(PUZZLE_INPUT);

    LightGrid airfieldLights = new(puzzleInput);

    int part1Answer = airfieldLights.CenterLight();
    string part2Answer = airfieldLights.OrientLights();

    Console.WriteLine($"Part 1: The ID of the light in the center of the field is {part1Answer}.");
    Console.WriteLine($"Part 2: The coordinate of the light with ID 2026 is at {part2Answer}.");
}
catch (Exception e)
{
    Console.WriteLine(e);
}