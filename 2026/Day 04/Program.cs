using System.Text;

try
{
    const string PUZZLE_INPUT = "PuzzleInput.txt";
    string[] puzzleInput = File.ReadAllLines(PUZZLE_INPUT);

    static bool ValidateCode(string barCode, char[] instruction)
    {
        int instPtr = 0;
        for (int i = 0; i < barCode.Length; i++)
        {
            instPtr = i % instruction.Length;

            if (barCode[i] != instruction[instPtr] && barCode[i] != '?') return false;
        }
        return true;
    }

    static int ProcessBarcode(string barCode)
    {
        int numDistinct = barCode.Distinct().Count();

        //Pre processing to handle easy cases
        if (numDistinct == 1) return 1; // all ? or all the same letter 
        if (numDistinct == 2 && barCode.Contains('?')) return 1; // all ? and a letter. 
        if (numDistinct == barCode.Length && !barCode.Contains('?')) return barCode.Length; // catches codes like "abc"

        for (int chunkLength = 1; chunkLength <= barCode.Length; chunkLength++)
        {
            List<char[]> chunks = [.. barCode.Chunk(chunkLength)];
            char[] testPattern = new char[chunkLength];
            bool isGood = true;
            for (int x = 0; x < chunkLength; x++)
            {
                testPattern[x] = chunks[0][x];
                for (int y = 1; y < chunks.Count && x < chunks[y].Length; y++)
                {
                    char newChar = chunks[y][x];
                    if (testPattern[x] == newChar) continue;

                    if (testPattern[x] == '?')
                    {
                        testPattern[x] = newChar;
                    }
                    else if (newChar != '?' && (testPattern[x] != newChar))
                    {
                        isGood = false;
                        break;
                    }
                }
            }
            if(isGood && ValidateCode(barCode, testPattern)) return chunkLength; //ValidateCode is overkill, but you know how it is.
        }

        Console.WriteLine($"failed to find a match {barCode}");
        return 0;
    }

    StringBuilder partTwo = new();
    foreach (string s in puzzleInput)
    {
        partTwo.Append(s);
    }

    int part1Answer = puzzleInput.Sum(ProcessBarcode);
    int part2Answer = ProcessBarcode(partTwo.ToString());

    Console.WriteLine($"Part 1: The sum of the instruction lengths for the barcodes is {part1Answer}.");
    Console.WriteLine($"Part 2: The length of the instruction for one big barcode is {part2Answer}.");
}
catch (Exception e)
{
    Console.WriteLine(e);
}