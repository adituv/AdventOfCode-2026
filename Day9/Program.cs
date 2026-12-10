using Day9;

string input = Console.In.ReadToEnd();
CircuitGrid g = CircuitGrid.Parse(input);

g.SimpleRepair();
Console.WriteLine("Part 1: {0}", g.PrintingTime());

int damagedCellCount = int.MaxValue;
while (g.GetDamagedCellCount() < damagedCellCount)
{
    damagedCellCount = g.GetDamagedCellCount();
    g.ExtendSegments();
    g.SimpleRepair();
}

if (damagedCellCount == 0)
{
    Console.WriteLine("Part 2: {0}", g.PrintingTime());
}
else
{
    Console.WriteLine("After extending while avoiding loops, there are {0} damaged cells remaining.", damagedCellCount);
}
