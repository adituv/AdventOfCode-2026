namespace Day5;

public delegate int Operation(int input);

public static class Operations
{
    private static Operation Append(int x)
    {
        return cur =>
        {
            if (cur == 0) return x;
            return 10 * cur + x;
        };
    }

    private static Operation Multiply(int x)
    {
        return cur => cur * x;
    }

    private static Operation Divide(int x)
    {
        if (x == 0)
        {
            throw new ArgumentException("Divide by zero");
        }
        
        return cur => cur / x;
    }

    private static Operation Replace(int x, int y)
    {
        return cur =>
        {
            var curStr = cur.ToString();
            var newStr = curStr.Replace(x.ToString(), y.ToString());
            return int.Parse(newStr);
        };
    }

    private static Operation ToOctal => cur => int.Parse(Convert.ToString(cur, 8));

    private static Operation Backspace => cur => cur / 10;
    
    public static bool TryParseOperation(ref ReadOnlySpan<char> cursor, out Operation? op)
    {
        op = null;
        ReadOnlySpan<char> originalCursor = cursor;
        
        if (!ParseHelpers.TryParseExpected(ref cursor, "["))
        {
            cursor = originalCursor;
            return false;
        }
    
        if (ParseHelpers.TryParseExpected(ref cursor, "bksp"))
        {
            op = Backspace;
        }
        else if (ParseHelpers.TryParseExpected(ref cursor, "oct"))
        {
            op = ToOctal;
        }
        else if (ParseHelpers.TryParseExpected(ref cursor, "*"))
        {
            int a = ParseHelpers.ParseInt(ref cursor);
            op = Multiply(a);
        } 
        else if (ParseHelpers.TryParseExpected(ref cursor, "/"))
        {
            int a = ParseHelpers.ParseInt(ref cursor);
            op = Divide(a);
        }
        else if (cursor[0] is >= '0' and <= '9')
        {
            int a = ParseHelpers.ParseInt(ref cursor);

            if (cursor[0] == '-' && cursor[1] == '>')
            {
                cursor = cursor.Slice(2);
                int b = ParseHelpers.ParseInt(ref cursor);
                op = Replace(a, b);
            }
            else
            {
                op = Append(a);
            }
        }
        else
        {
            cursor = originalCursor;
            return false;
        }

        if (!ParseHelpers.TryParseExpected(ref cursor, "]"))
        {
            op = null;
            cursor = originalCursor;
            return false;
        }

        return true;
    }
}
