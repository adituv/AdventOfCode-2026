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

List<float[]> BuildMatrix(List<Rule> rules, Dictionary<string,int> variableIndices)
{
    int rowLength = variableIndices.Count + 2;
    int xidx = variableIndices.Count;
    int yidx = xidx + 1;
    
    List<float[]> matrix = [];
    
    foreach (var rule in rules)
    {
        float[] row = new float[rowLength];

        switch (rule)
        {
            case ExactRule r:
                row[variableIndices[r.Name]] = 1;
                row[xidx] = r.Position.X;
                row[yidx] = r.Position.Y;
                break;
            case BetweenRule r:
                row[variableIndices[r.Name]] = 1;
                row[variableIndices[r.C1]] = -0.5f;
                row[variableIndices[r.C2]] = -0.5f;
                break;
            case FromRule r:
                // y = x + (a,b)
                // y - x = (a,b)
                row[variableIndices[r.Name]] = 1;
                row[variableIndices[r.Origin]] = -1;
                row[xidx] = r.Offset.X;
                row[yidx] = r.Offset.Y;
                break;
        }

        matrix.Add(row);
    }

    return matrix;
}

void PrintMatrix(List<float[]> matrix)
{
    for (int i = 0; i < matrix.Count; i++)
    {
        for (int j = 0; j < matrix[0].Length; j++)
        {
            Console.Write($"{matrix[i][j],4:F1}  ");
        }

        Console.WriteLine();
    }

    Console.WriteLine();
}

// Reduce the input augmented matrix to row canonical form
float[][] ReduceMatrix(List<float[]> matrix, int augmentedColumns)
{
    int mHeight = matrix.Count;
    int mWidth = matrix[0].Length;

    // k is the next row to swap to.  If no variables are free, k = c
    // If a variable turns out to be free, k will no longer be the same as c
    int k = 0;
    
    // For each column:
    // * Find the row with the largest value in that column
    // * Swap that row 
    // * Make all other rows have value zero in that column
    // * Normalize the row used earlier
    for (int c = 0; c < mWidth - augmentedColumns && k < mHeight; c++)
    {
        var matrixWithIndices = matrix.Select((r, idx) => (r, idx));
        var (row, rowIndex) = matrixWithIndices.Skip(k).OrderByDescending(ri => Math.Abs(ri.r[c])).First();

        if (row[c] == 0)
        {
            continue;
        }

        (matrix[k], matrix[rowIndex]) = (matrix[rowIndex], matrix[k]);
        
        for (int i = 0; i < mHeight; i++)
        {
            if (i == k) continue;

            float pivot = matrix[i][c] / matrix[k][c];
            
            for (int j = 0; j < mWidth; j++)
            {
                matrix[i][j] -= pivot * matrix[k][j];
            }
        }

        float rowFactor = matrix[k][c];
        for (int j = 0; j < mWidth; j++)
        {
            matrix[k][j] /= rowFactor;
        }
        
        k++;
    }
    
    return matrix.ToArray();
}

string input = Console.In.ReadToEnd();
var (rules, variables) = ParseInput(input);

// Force variable "X" to have index 0 so it is always calculated by
// the Gauss-Jordan elimination
variables.Remove("X");
var variableIndices = variables
        .Select((v, i) => new KeyValuePair<string, int>(v, i+1))
        .ToDictionary();
variableIndices["X"] = 0;

// Indices of the columns representing the X and Y coordinates
int xidx = variableIndices.Count;
int yidx = xidx + 1;

var matrix = BuildMatrix(rules, variableIndices);
var reduced = ReduceMatrix(matrix, 1);

Console.WriteLine("X is at {0},{1}", reduced[0][xidx], reduced[1][yidx]);

record ExactRule(string Name, (int X, int Y) Position);
record BetweenRule(string Name, string C1, string C2);
record FromRule(string Name, (int X, int Y) Offset, string Origin);
union Rule(ExactRule, BetweenRule, FromRule);
