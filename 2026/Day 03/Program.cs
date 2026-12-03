using BKH.Geometry;

try
{
    const string PUZZLE_INPUT = "PuzzleInput.txt";
    string[] puzzleInput = File.ReadAllLines(PUZZLE_INPUT);

    List<Point2D> theMap = [];
    HashSet<Point2D> treeHash = [];

    foreach (Point2D p in from y in Enumerable.Range(0, puzzleInput.Length)
                          from x in Enumerable.Range(0, puzzleInput[0].Length)
                          where puzzleInput[y][x] == '#'
                          select new Point2D(x, y))
    {
        treeHash.Add(p);
        theMap.Add(p);
    }

    int part1Answer = 0;
    int part2Answer = 0;
    
    foreach (Point2D tree1 in theMap)
    {
        foreach (Point2D tree2 in theMap.Where(nextTree => (tree1.X < nextTree.X && tree1.Y <= nextTree.Y)))
        {
            Point2D treeOffset = tree2 - tree1;
            Point2D tree3 = new(tree2.X - treeOffset.Y, tree2.Y + treeOffset.X);
            if (!treeHash.Contains(tree3)) continue; //early exit 

            Point2D tree4 = new(tree3.X - treeOffset.X, tree3.Y - treeOffset.Y);
            if (!treeHash.Contains(tree4)) continue; //early exit 

            if (tree1.Y == tree2.Y) part1Answer++; //grid align check
            part2Answer++;
        }
    }

    Console.WriteLine($"Part 1: There are {part1Answer} square sets of trees.");
    Console.WriteLine($"Part 2: Allowing for rotated squares, there are {part2Answer} sets of trees.");
}
catch (Exception e)
{
    Console.WriteLine(e);
}