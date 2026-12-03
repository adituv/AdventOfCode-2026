// Advent of Code 2026, Problem #3
// Given a rectangular grid where each space contains either '#' or '.',
// how many squares formed by four '#' symbols are there?

using System.Diagnostics;

namespace Day3.V1
{
    // Represents a possibly-rotated square on the grid
    // Rotation encodes the coordinate offset of each corner:
    //  * Top left corner is at (X+R, Y)
    //  * Top right corner is at (X+W, Y+R)
    //  * Bottom right corner is at (X+W-R, Y+W)
    //  * Bottom left corner is at (X, Y+W-R)
    /*
     *      0 1 2 3 4
     *    0 . # . . .
     *    1 . . . . #
     *    2 . . . . .
     *    3 # . . . .
     *    4 . . . # .
     *
     *  Width = 4, Rotation = 1
     */
    record Square(int X, int Y, int Width, int Rotation)
    {
        public bool HasCornerAt(int x, int y)
        {
            bool isTopLeft = (x == (X + Rotation) && y == Y);
            bool isTopRight = (x == (X + Width) && y == (Y + Rotation));
            bool isBottomRight = (x == (X + Width - Rotation) && y == (Y + Width));
            bool isBottomLeft = (x == X && y == (Y + Width - Rotation));

            return isTopLeft || isTopRight || isBottomRight || isBottomLeft;
        }
    }
    
    public static class Program
    {
        public static void Main()
        {
            var sw = new Stopwatch();
            sw.Start();

            var possibleSquares = new HashSet<Square>();

            var y = 0;

            string? input = Console.ReadLine()?.TrimEnd('\r', '\n');
            var width = input?.Length ?? 0;

            while (!string.IsNullOrWhiteSpace(input))
            {
                var x = 0;
    
                Console.WriteLine("Processing line {0} (t={1})", y+1, sw.Elapsed.TotalSeconds);
    
                foreach (var c in input)
                {
                    if (c == '#')
                    {
                        // Add all possible squares with top left corner (x,y) to the list of squares
                        for (int w = 1; w <= (width-x); w++)
                        {
                            for (int r = 0; r < w; r++)
                            {
                                possibleSquares.Add(new(x-r,y,w,r));
                            }
                        }
                    }
                    else if (c == '.')
                    {
                        possibleSquares.RemoveWhere(sq => sq.HasCornerAt(x, y));
                    }

                    x++;
                }
    
                y++;
                input = Console.ReadLine()?.TrimEnd('\r', '\n');
            }

            // Remove possible squares that extend outside the grid vertically
            possibleSquares.RemoveWhere(sq => sq.Y + sq.Width >= width);

            sw.Stop();
            Console.WriteLine("Finished building set of squares (t={0})", sw.Elapsed.TotalSeconds);

            Console.WriteLine("(Part 1) Number of squares: {0}", possibleSquares.Count(sq => sq.Rotation == 0));
            Console.WriteLine("(Part 2) Number of squares including rotation: {0}", possibleSquares.Count);
        }
    }
}
