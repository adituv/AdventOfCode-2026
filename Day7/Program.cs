// Advent of Code 2026, Problem #7
// Solution to part 2, as the part 1 solution does not work for part 2
// See Part1.cs for the part 1 solution

// * Parse all equations
// * Collect all variables appearing in the equations
// * Create a matrix representing all the equations
// * Gauss-Jordan Elimination to reduce matrix
// * Get value of X

using System.Text.RegularExpressions;

(List<Rule> Rules, HashSet<string> Variables) ParseInput(string input)
{
    Regex atRegex = new Regex(@"^([A-Z]+) is at (\d+),(\d+)$", RegexOptions.AnyNewLine | RegexOptions.Multiline);
    Regex betweenRegex = new Regex(@"^([A-Z]+) is between ([A-Z]+) and ([A-Z]+)$",
        RegexOptions.AnyNewLine | RegexOptions.Multiline);
    Regex fromRegex = new Regex(@"^([A-Z]+) is ([+-]\d+),([+-]\d+) from ([A-Z]+)$",
        RegexOptions.AnyNewLine | RegexOptions.Multiline);

    List<Rule> allRules = [];
    HashSet<string> variableNames = [];

    foreach (Match match in atRegex.Matches(input))
    {
        string name = match.Groups[1].Value;
        int x = int.Parse(match.Groups[2].Value);
        int y = int.Parse(match.Groups[3].Value);

        allRules.Add(new ExactRule(name, (x, y)));
        variableNames.Add(name);
    }

    foreach (Match match in betweenRegex.Matches(input))
    {
        string name = match.Groups[1].Value;
        string c1 = match.Groups[2].Value;
        string c2 = match.Groups[3].Value;

        allRules.Add(new BetweenRule(name, c1, c2));
        variableNames.Add(name);
        variableNames.Add(c1);
        variableNames.Add(c2);
    }

    foreach (Match match in fromRegex.Matches(input))
    {
        string name = match.Groups[1].Value;
        int dx = int.Parse(match.Groups[2].Value);
        int dy = int.Parse(match.Groups[3].Value);
        string c1 = match.Groups[4].Value;

        allRules.Add(new FromRule(name, (dx, dy), c1));
        variableNames.Add(name);
        variableNames.Add(c1);
    }

    return (allRules, variableNames);
}

string input = Console.In.ReadToEnd();
var (rules, variables) = ParseInput(input);

throw new NotImplementedException();

record ExactRule(string Name, (int X, int Y) Position);

record BetweenRule(string Name, string C1, string C2);

record FromRule(string Name, (int X, int Y) Offset, string Origin);

union Rule(ExactRule, BetweenRule, FromRule)
{
    public string GetName()
    {
        return this switch
        {
            ExactRule r => r.Name,
            BetweenRule r => r.Name,
            FromRule r => r.Name
        };
    }
}