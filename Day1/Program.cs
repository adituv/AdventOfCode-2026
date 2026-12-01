// Advent of Code 2026, Problem #1
// Find the product of the three most common IDs in the input list

// Naive solution: count how often each number occurs, then select
// the top 3 and multiply them

Dictionary<int, int> frequencies = [];
string? input;

do
{
    input = Console.ReadLine();
    if (int.TryParse(input, out int number))
    {
        frequencies[number] = frequencies.GetValueOrDefault(number) + 1;
    }
} while (!string.IsNullOrWhiteSpace(input));

var threeMostCommon = frequencies
    .OrderByDescending(f => f.Value)
    .Take(3)
    .ToArray();
var mostCommonProduct = threeMostCommon.Aggregate(1, (current, f) => current * f.Key);

Console.WriteLine("3 most common numbers:");
foreach (var item in threeMostCommon)
{
    Console.Write(" {0}", item.Key);
}

Console.WriteLine("\nProduct: {0}\n\n", mostCommonProduct);

// Problem #1, part 2: what is the product of the three least common numbers?
var threeLeastCommon = frequencies
    .OrderBy(f => f.Value)
    .Take(3)
    .ToArray();
var leastCommonProduct = threeLeastCommon.Aggregate(1, (current, f) => current * f.Key);

Console.WriteLine("3 least common numbers:");
foreach (var item in threeLeastCommon)
{
    Console.Write(" {0}", item.Key);
}

Console.WriteLine("\nProduct: {0}\n\n", leastCommonProduct);
