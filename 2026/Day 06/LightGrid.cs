namespace Day_06;
using BKH.Geometry;
using System.Numerics;
internal class LightGrid 
{
    private readonly Dictionary<Point2D, int> _theMap = [];
    private readonly int maxX = 0;
    private readonly int maxY = 0;


    public LightGrid(string[] puzzleInput)
    {
        Dictionary<int, List<int>> theGrid = [];

        void AddLink(int FromID, int DestID)
        {
            if (!theGrid.TryGetValue(FromID, out _)) theGrid.Add(FromID, []);
            theGrid[FromID].Add(DestID);
        }

        void BreakLink(int FromID, int DestID)
        {
            theGrid[FromID].Remove(DestID);
            theGrid[DestID].Remove(FromID);
        }

        foreach (string line in puzzleInput)
        {
            var split = line.Split('-');
            int FromID = int.Parse(split.First());
            List<int> linkedIDs = [.. split.Last().Split(',').Select(int.Parse)];

            foreach(int DestID in linkedIDs)
            {
                AddLink(FromID, DestID);
                AddLink(DestID, FromID);
            }
        }

        //Set three points we can put on the grid. One corner, and one to the right and above it.
        //Break the links in theGrid so we can easier deduce side items.
        int cornerID = theGrid.Where(x => x.Value.Count == 2).First().Key;
        _theMap.Add(Point2D.Origin, cornerID);

        int tempID = theGrid[cornerID].First();
        _theMap.Add(Point2D.Origin.OrthogonalNeighbor(Point2D.Direction.Right), tempID);
        BreakLink(cornerID, tempID);

        tempID = theGrid[cornerID].Last();
        _theMap.Add(Point2D.Origin.OrthogonalNeighbor(Point2D.Direction.Up), tempID);
        BreakLink(cornerID, tempID);

        bool isDone = false;
        Point2D cursor = new(1, 1);
        do
        {
            //Console.WriteLine($"Cursor at {cursor}");
            if (!_theMap.TryGetValue(cursor.OrthogonalNeighbor(Point2D.Direction.Down), out int idDown))
            {
                cursor = new(1, cursor.Y + 1);
               // Console.WriteLine($"Failed to get down. new cursor: {cursor}");
                continue;
            }

            if (!_theMap.TryGetValue(cursor.OrthogonalNeighbor(Point2D.Direction.Left), out int idLeft))
            {
                isDone = true;
                //Console.WriteLine($"Failed to get left isDone flag set");
                continue;
            }

            int idExclude = _theMap[cursor.DiagonalNeighbor(Point2D.Quadrant.LowerLeft)];
            //Console.WriteLine($"L: {idLeft} D: {idDown} E:{idExclude}");

            var intersectIDs = theGrid[idLeft].Intersect(theGrid[idDown]).Where(x => x != idExclude);
            //Console.Write("intersects found: ");
            //foreach (int id in intersectIDs) Console.Write($"{id} ");
            //Console.WriteLine();

            if (intersectIDs.Count() == 1)
            {
                tempID = intersectIDs.First();
                _theMap.TryAdd(cursor, tempID);
                //Console.WriteLine($"Adding {tempID} at {cursor}");
                BreakLink(idLeft, tempID);
                BreakLink(idDown, tempID);
            }
            else
            {
                Console.WriteLine($"Too many / too few intersections:: theGrid[{idLeft}].Intersect(theGrid[{idDown}])  count {intersectIDs.Count()}");
            }

            void FillMap(int id, Point2D.Quadrant dir)
            {
                if (theGrid[id].Count == 1)
                {
                    tempID = theGrid[id][0];
                    //Console.WriteLine($"Adding {tempID} at ({cursor.DiagonalNeighbor(dir)}");
                    _theMap.TryAdd(cursor.DiagonalNeighbor(dir), tempID);
                    BreakLink(id, tempID);
                }
            }

            if( cursor.X == 1) FillMap(idLeft, Point2D.Quadrant.UpperLeft);
            if (cursor.Y == 1) FillMap(idDown, Point2D.Quadrant.LowerRight);

            cursor = cursor.OrthogonalNeighbor(Point2D.Direction.Right);
        } while (!isDone);

        maxX = _theMap.Keys.Max(x => x.X);
        maxY = _theMap.Keys.Max(x => x.Y);
    }

    public int CenterLight() => _theMap[new(maxX / 2, maxY / 2)];

    public string OrientLights()
    {
        static void CalcVectors(List<Point2D> vectors, List<Point2D> source)
        {
            vectors.Clear();
            vectors.Add(source[1] - source[0]);
            vectors.Add(source[2] - source[1]);
            vectors.Add(source[0] - source[2]);
        }

        static List<Point2D> LoadIDsFromMap(Dictionary<Point2D, int> map) => [
                map.Where(x => x.Value == 1).First().Key,
                map.Where(x => x.Value == 2).First().Key,
                map.Where(x => x.Value == 3).First().Key,
                map.Where(x => x.Value == 2026).First().Key,
            ];



        //The light with ID 1 goes at coordinates 47,30.
        //The light with ID 2 goes at coordinates 29,59.
        //The light with ID 3 goes at coordinates 56,35.

        List<Point2D> RealID = [new(47, 30), new(29, 59), new(56, 35)];

        List<Point2D> RealID_Vectors = [];
        CalcVectors(RealID_Vectors, RealID);

        List<Point2D> CurrID = LoadIDsFromMap(_theMap);
        List<Point2D> CurrID_Vectors = [];
        CalcVectors(CurrID_Vectors, CurrID);

        //void FlipX() 
        //{ 
        //    for (int y = 0; y <= maxY; y++)
        //    {
        //        for (int x = 0; x < maxX / 2; x++)
        //        {
        //            Point2D A = new(x, y);
        //            Point2D B = new(maxX - x, y);
        //            (_theMap[A], _theMap[B]) = (_theMap[B], _theMap[A]);
        //        }
        //    }
        //}

        //void FlipY()
        //{
        //    //flip on y
        //    for (int x = 0; x <= maxX; x++)
        //    {
        //        for (int y = 0; y < maxY / 2; y++)
        //        {
        //            Point2D A = new(x, y);
        //            Point2D B = new(x, maxY - y);
        //            (_theMap[A], _theMap[B]) = (_theMap[B], _theMap[A]);
        //        }
        //    }
        //}

   
        for (int rot = 0; rot < 360;  rot += 45)
        {
            for(int i = 0; i < CurrID.Count; i++)
            {
                Point2D newPos = new(TranslatePosition(CurrID[i], rot));
                CurrID[i] = newPos;
            }
            CalcVectors(CurrID_Vectors, CurrID);

            //Console.WriteLine(rot);
            bool isAnswer = true;

            for (int i = 0; i < CurrID_Vectors.Count; i++)
            {
                //Console.WriteLine($"{CurrID[i]} {CurrID_Vectors[i]}  {RealID_Vectors[i]}");
                isAnswer = isAnswer && CurrID_Vectors[i] == RealID_Vectors[i];
            }

            if (isAnswer) 
            {
                return (CurrID[3] + (RealID[0] - CurrID[0])).ToString();
            }
        }

        return "-0,-0";
    }

    public (int x, int y) TranslatePosition(Point2D pos, int _totalRotation)
    {
        //Offset that centerpoint 
        //float centerPoint = (float)(TileSize - 1) / 2;
        float centerPoint = 20;

        Vector2 coords = new(pos.X, pos.Y);

        // positive angles indicates a CCW rotation, negative, CW.
        Matrix3x2 rotationMatrix = _totalRotation switch
        {
            0 => Matrix3x2.CreateRotation(0, new Vector2(centerPoint, centerPoint)),
            45 or -315 => Matrix3x2.CreateRotation((float)(Math.PI / 4), new Vector2(centerPoint, centerPoint)),
            90 or -270 => Matrix3x2.CreateRotation((float)(Math.PI / 2), new Vector2(centerPoint, centerPoint)),
            135 or -225 => Matrix3x2.CreateRotation((float)((3 * Math.PI) / 4), new Vector2(centerPoint, centerPoint)),
            180 or -180 => Matrix3x2.CreateRotation((float)Math.PI, new Vector2(centerPoint, centerPoint)),
            225 or -135 => Matrix3x2.CreateRotation((float)((5 * Math.PI) / 4), new Vector2(centerPoint, centerPoint)),
            270 or -90 => Matrix3x2.CreateRotation((float)((3 * Math.PI) / 2), new Vector2(centerPoint, centerPoint)),
            315 or -45 => Matrix3x2.CreateRotation((float)((7 * Math.PI) / 4), new Vector2(centerPoint, centerPoint)),
            _ => throw new NotImplementedException($"Unknown rotaton. {_totalRotation}")
        };

        coords = Vector2.Transform(coords, rotationMatrix); // rotate the grid around the center point. 

        //flip AFTER rotation.
        //if (_isFlipped) coords.X = -coords.X + (TileSize - 1);

        return ((int)coords.X, (int)coords.Y);
    }
}



