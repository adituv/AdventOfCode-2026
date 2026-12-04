// Advent of Code 2026, Problem #4
// Find the shortest pattern that, when repeated, can match
// each input.

using System.Diagnostics;

string FindPattern(string input, out int patternLength)
{
    bool TryMakePattern(ref char[] pattern, int patternLength)
    {
        for (int i = 0; i < input.Length; i++)
        {
            var c = input[i];
            var p = pattern[i % patternLength];
            
            if (c != '?' && p != c)
            {
                if (p == '?')
                {
                    pattern[i % patternLength] = c;
                }
                else
                {
                    return false;
                }
            }
        }

        return true;
    }


    var pattern = new char[input.Length];
    
    for (patternLength = 1; patternLength <= input.Length; patternLength++)
    {
        for (int i = 0; i < patternLength; i++)
        {
            pattern[i] = '?';
        }
        
        if (TryMakePattern(ref pattern, patternLength))
        {
            break;
        }
    }

    return new string(pattern, 0, patternLength);
}

var allInput = Console.In.ReadToEnd();
var totalLength = 0;

foreach (var line in allInput.EnumerateLines())
{
    var input = line.ToString();
    if (string.IsNullOrWhiteSpace(input))
    {
        break;
    }
    
    var pattern = FindPattern(input, out int patternLength);

    totalLength += patternLength;
    
    Debug.WriteLine("Pattern \"{0}\" => \"{1}\" (length {2})", input, pattern, patternLength);
}

Console.WriteLine("(Part 1) Total pattern length is {0}", totalLength);

var longBarcode = allInput.ReplaceLineEndings("");
var longPattern = FindPattern(longBarcode, out var length);
Debug.WriteLine("Pattern \"{0}\" => \"{1}\" (length {2})", longBarcode, longPattern, length);
Console.WriteLine("Long barcode length is {0}", length);
