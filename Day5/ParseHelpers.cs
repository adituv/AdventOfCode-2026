namespace Day5;

public static class ParseHelpers
{
    public static bool TryParseExpected(ref ReadOnlySpan<char> str, string expected)
    {
        if (str.StartsWith(expected))
        {
            str = str.Slice(expected.Length);
            return true;
        }

        return false;
    }

    public static void ParseExpected(ref ReadOnlySpan<char> str, string expected)
    {
        if (!TryParseExpected(ref str, expected))
        {
            throw new FormatException($"Expected \"{expected}\" not found in \"{str.ToString()}\")");
        }
    }

    public static int ParseInt(ref ReadOnlySpan<char> str)
    {
        if (str[0] is < '0' or > '9')
        {
            throw new FormatException("Not a number");
        }

        int result = 0;
    
        while (str[0] is >= '0' and <= '9')
        {
            result *= 10;
            result += str[0] - '0';
            str = str.Slice(1);
        }

        return result;
    }
}