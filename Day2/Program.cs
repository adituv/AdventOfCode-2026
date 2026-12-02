// Advent of Code 2026, Problem #2
// * You have a directed graph of six nodes, each connected to the next, and the last looping back to the first.
//   These nodes are called r,o,y,g,b,v.  Each edge has weight (distance) 1.
// * You are given a sequence of nodes that are visited in that order, but with intermediate nodes omitted
//   from the input.  (i.e.  "g, o" would mean visiting "o,y,g" then "b,v,r,o")
// * What is the minimum distance travelled to satisfy the input?
// 
// Mapping each node to the distance required to reach this node after leaving "r", this problem is almost
// equivalent to sum of differences (modulo 6).  The exception is that X->X is distance 6 instead of 0.

// Mapping from character representing a node in the input to its distance from the "r" node
Dictionary<char, int> nodeValueMapping = new() {
    // Setting 'r' to 6 simplifies the solution to part 2, 
    // while leaving the solution to part 1 unchanged
    { 'r', 6 },
    { 'o', 1 },
    { 'y', 2 },
    { 'g', 3 },
    { 'b', 4 },
    { 'v', 5 }
};

int GetDistanceTravelled(IEnumerable<char> s)
{
    int total = 0;
    int last = nodeValueMapping['r'];
    foreach (char c in s)
    {
        if (!nodeValueMapping.TryGetValue(c, out int next))
        {
            continue;
        }
    
        int diff = next - last;
    
        // Because the same node twice means travelling a full circuit, a difference of 0 means travelling 6 units.
        // You can't travel backwards, so negative values also mean adding an additional full circuit
        if (diff < 1)
        {
            diff += 6;
        }
        total += diff;
        last = next;
    }

    return total;
}

string input = Console.In.ReadToEnd();
Console.WriteLine("Distance travelled: {0}", GetDistanceTravelled(input));

// Part 2: which permutation of the input nodes maximises the distance travelled?  What is that distance?
// Travelling from X to X is the maximum of 6.  Travelling from X to (X-1) is next, at 5.
// Apply the mapping from part 1, and sort descending.

var longestPath = input.OrderByDescending(c => nodeValueMapping.GetValueOrDefault(c));
Console.WriteLine("Longest distance: {0}", GetDistanceTravelled(longestPath));
