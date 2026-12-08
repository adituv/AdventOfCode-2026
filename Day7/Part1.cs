// Advent of Code 2026, Problem #7
// Solution to part 1 only, as the lazy evaluation method used here
// does not apply to part 2

namespace Day7;

using System.Text.RegularExpressions;

public static class Part1
{
    private static void ParseInput(string input)
    {
        Regex atRegex = new Regex(@"^([A-Z]+) is at (\d+),(\d+)$", RegexOptions.AnyNewLine | RegexOptions.Multiline);
        Regex betweenRegex = new Regex(@"^([A-Z]+) is between ([A-Z]+) and ([A-Z]+)$",
            RegexOptions.AnyNewLine | RegexOptions.Multiline);
        Regex fromRegex = new Regex(@"^([A-Z]+) is ([+-]\d+),([+-]\d+) from ([A-Z]+)$",
            RegexOptions.AnyNewLine | RegexOptions.Multiline);

        foreach (Match match in atRegex.Matches(input))
        {
            string name = match.Groups[1].Value;
            int x = int.Parse(match.Groups[2].Value);
            int y = int.Parse(match.Groups[3].Value);

            Coordinates.AddToUniverse(name, new(_ => (x, y), $"Exact {(x,y)}"));
        }

        foreach (Match match in betweenRegex.Matches(input))
        {
            string name = match.Groups[1].Value;
            string c1 = match.Groups[2].Value;
            string c2 = match.Groups[3].Value;

            Coordinates.AddToUniverse(name, new(universe =>
            {
                var (x1, y1) = universe[c1].Value;
                var (x2, y2) = universe[c2].Value;

                return ((x1 + x2) / 2, (y1 + y2) / 2);
            }));
        }

        foreach (Match match in fromRegex.Matches(input))
        {
            string name = match.Groups[1].Value;
            int dx = int.Parse(match.Groups[2].Value);
            int dy = int.Parse(match.Groups[3].Value);
            string c1 = match.Groups[4].Value;

            Coordinates.AddToUniverse(name, new(universe =>
            {
                var (x1, y1) = universe[c1].Value;
                return (x1 + dx, y1 + dy);
            }));
        }
    }

    public static void Main()
    {
        string input = Console.In.ReadToEnd();
        ParseInput(input);

        var shovel = Coordinates.GetCoord("SHOVEL");

        if (shovel is null)
        {
            Console.WriteLine("SHOVEL not found!");
        }
        else
        {
            Console.WriteLine("SHOVEL is at ({0},{1})", shovel.Value.X, shovel.Value.Y);
        }
    }
    
    private class Coordinates(Func<Dictionary<string, Coordinates>, (int, int)> evaluator, string? debugText = null)
    {
        private (int, int)? coords = null;
        private static Dictionary<string, Coordinates> universe = [];

        public (int X, int Y) Value
        {
            get
            {
                coords ??= evaluator(universe);

                return coords.Value;
            }
        }

        public static void AddToUniverse(string name, Coordinates coords)
        {
            universe[name] = coords;
        }

        public static Coordinates? GetCoord(string name)
        {
            return universe.GetValueOrDefault(name);
        }
    }
}
