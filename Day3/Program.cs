// Advent of Code 2026, Problem #3
// Given a rectangular grid where each space contains either '#' or '.',
// how many squares formed by four '#' symbols are there?

using System.Collections;
using System.Diagnostics;

string input = Console.In.ReadToEnd();

var sw = Stopwatch.StartNew();
var grid = new Grid(input);
sw.Stop();

Console.WriteLine("Grid constructed in {0} seconds.", sw.Elapsed.TotalSeconds);

int numSquares = 0;

sw.Restart();

for (int y = 0; y < grid.Height; y++)
{
    for (int x = 0; x < grid.Width; x++)
    {
        numSquares += grid.CountUnrotatedSquaresAt(x, y);
    }
}

sw.Stop();

Console.WriteLine("(Part 1) unrotated squares counted in {0} seconds", sw.Elapsed.TotalSeconds);
Console.WriteLine("(Part 1) number of unrotated squares = {0}", numSquares);

numSquares = 0;


sw.Restart();

for (int y = 0; y < grid.Height; y++)
{
    for (int x = 0; x < grid.Width; x++)
    {
        numSquares += grid.CountSquaresAt(x, y);
    }
}

sw.Stop();

Console.WriteLine("(Part 2) squares counted in {0} seconds.", sw.Elapsed.TotalSeconds);
Console.WriteLine("(Part 2) number of squares = {0} ", numSquares);

class Grid
{
    private readonly BitArray _trees;

    public int Width { get; }
    public int Height { get; }

    public Grid(string input)
    {
        var lines = input.EnumerateLines();
        lines.MoveNext();
        Width = lines.Current.Length;
        Height = 1;
        foreach (var line in lines)
        {
            if (!string.IsNullOrWhiteSpace(line.ToString()))
            {
                Height++;   
            }
        }

        _trees = new(Width * Height);

        // Reset enumerator
        lines = input.EnumerateLines();

        int y = 0;
        foreach (var line in lines)
        {
            int x = 0;
            foreach (var c in line)
            {
                if (c == '#')
                {
                    _trees[y * Width + x] = true;
                }
                else if (c == '.')
                {
                    _trees[y * Width + x] = false;
                }
                else
                {
                    Console.WriteLine("Warning: unexpected input character {0} at ({1},{2})", c, x, y);
                }

                x++;
            }

            y++;
        }
    }

    private bool IsTreeAt(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
        {
            // Outside of grid
            return false;
        }

        return _trees[y * Width + x];
    }

    private bool IsSquare(int x, int y, int w, int r)
    {
        bool topLeft = IsTreeAt(x + r, y);
        bool topRight = IsTreeAt(x + w, y + r);
        bool botRight = IsTreeAt(x + w - r, y + w);
        bool botLeft = IsTreeAt(x, y + w - r);
                
        return topLeft && topRight && botRight && botLeft;
    }

    public int CountUnrotatedSquaresAt(int x, int y)
    {
        int numSquares = 0;
        for (int w = 1; w < Width - x; w++)
        {
            if (IsSquare(x, y, w, 0))
            {
                numSquares++;
            }
        }

        return numSquares;
    }

    public int CountSquaresAt(int x, int y)
    {
        int numSquares = 0;
        for (int w = 1; w < Width - x; w++)
        {
            for (int r = 0; r < w; r++)
            {
                if (IsSquare(x, y, w, r))
                {
                    Debug.WriteLine("Square at ({0}, {1}): (w={2}, r={3})", x, y, w, r);
                    numSquares++;
                }
            }
        }

        return numSquares;
    }
}