try
{
    const string PUZZLE_INPUT = "PuzzleInput.txt";
    const long PART_TWO_EXTENDER = 100000000000000;

    string[] puzzleInput = File.ReadAllLines(PUZZLE_INPUT);

    string seed = string.Empty;
    int pwStartIndex = 0;
    int pwLength = 0;

    foreach (string line in puzzleInput)
    {
        var split = line.Split(':', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (split[0] == "Password start") pwStartIndex = int.Parse(split[1]) - 1; //adjust for 0 bound array.
        if (split[0] == "Password length") pwLength = int.Parse(split[1]);
        if (split[0] == "Seed") seed = split[1];
    }

    //Do Part 1 the simulation way.
    List<char> answerCharList = [.. seed.ToCharArray()];
    int pwEndIndex = pwStartIndex + pwLength;
    int pass = 1;
    do
    {
        int startIndex = pass - 1;
        int endIndex = startIndex + pass;
        var newRange = answerCharList[startIndex..endIndex];
        newRange.Reverse();

        answerCharList.AddRange(newRange);

        pass++;
    } while (answerCharList.Count < pwStartIndex + pwEndIndex);

    string part1Answer = new([.. answerCharList[pwStartIndex..pwEndIndex]]);


    /*
     * Part 2 isn't nearly as easy.
     * From reddit, because this is capital M Math that I don't fully follow.
     * https://www.reddit.com/r/adventofcode/comments/1yfzghu/2026_day_8_word_pass/

    Assuming that:
    1) SL is seed length
    2) A password letter is at index i of a the long string 
    3) at step n the string was extended by a group of letters
    4) the password letter was at point k of this group 
    5) it was copied over from earlier position j

    Gives: 
    n = (1 + Math.Sqrt(8(i-SL) + 1)) / 2    //quadratic equation, I think. 
    k = i - SL - n(n-1)/2                   //triangular number formula is the last half of this one. . 
    j = 2n  - 2 - k                         //black magic. 
    */

    static char FindLetter(long i, string seed)
    {
        //number of items in the current chunk, given the position i.
        long n = (long)(1 + Math.Sqrt(8 * (i - seed.Length) + 1)) / 2;
        // position of the letter we want as found in the current chunk 
        long k = i - seed.Length - (n * (n - 1) / 2);
        // position of the letter we want in the next chunk. 
        long j = 2 * n - 2 - k;

        if (j < seed.Length) return seed[(int)j];

        return (FindLetter(j, seed));
    }

    answerCharList.Clear();
    long part2pwStart = pwStartIndex + PART_TWO_EXTENDER;
    
    for (long i = part2pwStart; i < part2pwStart + pwLength; i++)
    {
        answerCharList.Add(FindLetter(i, seed));
    }

    string part2Answer = new([.. answerCharList]);

    Console.WriteLine($"Part 1: The password is {part1Answer}.");
    Console.WriteLine($"Part 2: After correcting the start position, the new password is {part2Answer}.");
}
catch (Exception e)
{
    Console.WriteLine(e);
}