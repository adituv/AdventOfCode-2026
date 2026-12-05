// Advent of Code 2026, Problem #5
// Given some set of possible operations, what are the numbers possible
// to generate using just those operations?  AoC solution wants their sum.

// This can be expressed very naturally using the Set monad, so this solution
// attempts to use the Set monad through LINQ. NB. SelectMany is equivalent to
// monadic bind (Haskell `>>=`)

using Day5;

List<Operation> ParseInput()
{
    var operations = new List<Operation>();
    var input = Console.In.ReadToEnd().AsSpan();

    while (Operations.TryParseOperation(ref input, out var op))
    {
        operations.Add(op!);

        // Skip spaces
        while (ParseHelpers.TryParseExpected(ref input, " "))
        {
            // Do nothing
        }
    }

    return operations;
}

List<Operation> operations = ParseInput();

{
    // Part 1: all values reachable with any 3 button presses
    HashSet<int> possibleValues = [0];

    for (int i = 0; i < 3; i++)
    {
        var newValues = (from v in possibleValues
            from op in operations
            select op(v)).ToHashSet();

        possibleValues.UnionWith(newValues);
    }

    Console.WriteLine("(Part 1) Sum of possible values: {0}", possibleValues.Aggregate((x, y) => x + y));
}

{
    // Part 2: all values reachable with arbitrarily many button presses,
    // where any press that would result in 5+ digits is a no-op
    HashSet<int> possibleValues = [];
    HashSet<int> newValues = [0];

    // When possibleValues would remain unchanged, we have reached the fixed point
    while (!possibleValues.IsSupersetOf(newValues))
    {
        possibleValues.UnionWith(newValues);

        newValues = (from v in possibleValues
                from op in operations
                let x = op(v)
                where x < 10000
                select x
            ).ToHashSet();
    }

    Console.WriteLine("(Part 2) Sum of possible values: {0}", possibleValues.Aggregate((x, y) => x + y));
}
