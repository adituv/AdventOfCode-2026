// Advent of Code 2026, Problem #8

// Part 1: given a seed value, extend the seed with this algorithm
//   Step 0: Start with the seed
//   Step n: Copy N characters starting at position (N-1), reversed, to
//           the end of the string

using System.Text.RegularExpressions;

(string Seed, int StartPos, int Length) ParseInput(string input)
{
    var inputRegex = new Regex(@"^Seed: ([^\r\n]+)\r?\nPassword start: (\d+)\r?\nPassword length: (\d+)\r?\n?$");

    var match = inputRegex.Match(input);
    if (!match.Success)
    {
        throw new InvalidDataException("Invalid input");
    }
    
    return (match.Groups[1].Value, int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value));
}

// Get the index within the password that is copied to the given index
// to generate the password
long GetPreviousIndex(long index, int seedLength)
{
    if (index < seedLength)
    {
        return index;
    }

    // We are ignoring the seed and only considering the tail generated
    // through the password algorithm
    index -= seedLength;
    
    // Sum from 1 to n is = n(n+1)/2
    // Therefore we can solve for the step of the algorithm that generated the number
    //   n^2 + n - index = 0
    //   n = [sqrt(1 + 8*(index - seedLength)) - 1] / 2
    var iter = (long)Math.Floor(0.5 * Math.Sqrt(1 + 8 * index) - 0.5);
    var iterStartIndex = (iter * iter + iter) / 2;
    
    // Each iteration copies iter items reversed, from (iter-1) to 2*(iter-1) inclusive
    var copiedIndex = 2 * iter - (index - iterStartIndex);
    
    return copiedIndex;
}

int GetIndexInSeed(long index, int seedLength)
{
    while (index >= seedLength)
    {
        index = GetPreviousIndex(index, seedLength);
    }

    if (index < 0)
    {
        throw new Exception("Negative index");
    }
    
    return (int)index;
}

string GetPassword(string seed, long pwStart, int pwLength)
{
    var password = new char[pwLength];

    for (int i = 0; i < pwLength; i++)
    {
        password[i] = seed[GetIndexInSeed(pwStart + i, seed.Length)];
    }

    return new string(password);
}

var (seed, pwStart, pwLength) = ParseInput(Console.In.ReadToEnd().Trim());

// Input gives the password start 1-indexed
pwStart -= 1;

Console.WriteLine("Part 1 password: {0}", GetPassword(seed, pwStart, pwLength));
Console.WriteLine("Part 2 password: {0}", GetPassword(seed, pwStart + 100_000_000_000_000, pwLength));
