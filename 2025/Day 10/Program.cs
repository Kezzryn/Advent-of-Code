using AOC_2025_Day_10;

try
{
    const string PUZZLE_INPUT = "PuzzleInput.txt";
    const bool FIND_JOLTAGE = true;
    string[] puzzleInput = File.ReadAllLines(PUZZLE_INPUT);

    // https://old.reddit.com/r/adventofcode/comments/1pk87hl/2025_day_10_part_2_bifurcate_your_way_to_victory/

    List<ElfMachine> machines = [.. puzzleInput.Select(x => new ElfMachine(x))];


    static int FindButtonPresses(ElfMachine startingMachine, bool doJoltage = false)
    {
        int totalPresses = 100000;

        PriorityQueue<ElfMachine, int> queue = new();
        HashSet<int> inQueue = [];

        queue.Enqueue(startingMachine, 0);
        inQueue.Add(0);

        while(queue.TryDequeue(out ElfMachine? currentMachine, out int currentPriority))
        {
            if (currentPriority > totalPresses) break; // doesn't get any better than what we got.
            if (doJoltage && currentMachine.IsOverJoltage())  continue;
            
            //if (currentPriority > 15) continue;

            if (doJoltage ? currentMachine.IsJoltageCorrect() : currentMachine.IsIndicatorCorrect())
            { 
                totalPresses = currentPriority;
            }
            else
            {
                for (int i = 0; i < currentMachine.NumButtons(); i++)
                {
                    ElfMachine temp = new(currentMachine);
                    temp.PressButton(i);

                    //int hash = doJoltage ? temp.JoltageHash() : temp.CurrentLight();

                    if (inQueue.Add(temp.JoltageHash()))
                    {
                        queue.Enqueue(temp, currentPriority + 1);
                    }
                }
            }
        }
        return totalPresses;
    }

    int part1Answer = machines.Sum(x => FindButtonPresses(x));
    Console.WriteLine($"Part 1: {part1Answer}");

    int part2Answer = machines.Sum(x => FindButtonPresses(x, FIND_JOLTAGE));
    Console.WriteLine($"Part 2: {part2Answer}");
}
catch (Exception e)
{
    Console.WriteLine(e);
}