// Advent of Code 2026, Problem #6
// Given the edges of a finite square lattice with unknown node labels,
// find the label of the node in the exact centre.
//
// There is only an exact centre if there are an odd number of nodes,
// so I assume that.  Besides that, the centre node is the one with
// the least maximum distance to any other node.  As the maximum
// distance will always be to a corner, you only need to generate
// a grid containing distance to the nearest corner

using System.Text.RegularExpressions;

void AddEdge(ref Dictionary<int, HashSet<int>> edges, int key1, int key2)
{
    edges[key1] = edges.GetValueOrDefault(key1) ?? [];
    edges[key2] = edges.GetValueOrDefault(key2) ?? [];

    edges[key1].Add(key2);
    edges[key2].Add(key1);
}

Dictionary<int, HashSet<int>> ParseInput(string input)
{
    var lineRegex = new Regex(@"^(\d+)-(\d+)(?:,(\d+))*$",
        RegexOptions.AnyNewLine | RegexOptions.Compiled | RegexOptions.Multiline);

    var matches = lineRegex.Matches(input);
    var edges = new Dictionary<int, HashSet<int>>();

    foreach (Match m in matches)
    {
        var key1 = int.Parse(m.Groups[1].Value);
        var key2 = int.Parse(m.Groups[2].Value);

        AddEdge(ref edges, key1, key2);

        foreach (Capture c in m.Groups[3].Captures)
        {
            key2 = int.Parse(c.Value);
            AddEdge(ref edges, key1, key2);
        }
    }

    return edges;
}

Dictionary<int, int> MakeDistanceGrid(Dictionary<int, HashSet<int>> edges, int startNode)
{
    var distances = new Dictionary<int, int>();
    foreach (var key in edges.Keys)
    {
        distances.Add(key, int.MaxValue);
    }

    Queue<(int, int)> queue = new([(startNode, 0)]);

    while (queue.TryDequeue(out var kd))
    {
        var (key, distance) = kd;

        var existingDistance = distances[key];

        if (distance < existingDistance)
        {
            distances[key] = distance;

            foreach (var node in edges[key])
            {
                queue.Enqueue((node, distance + 1));
            }
        }
    }

    return distances;
}

var input = Console.In.ReadToEnd();
var edges = ParseInput(input);

// The corners are the four nodes with the least edges (each should have two)
var corners = edges.OrderBy(edge => edge.Value.Count)
    .Take(4)
    .Select(c => c.Key)
    .ToList();

// Generate the minimum distance from each node to any corner, bottom-up by starting at corners
// and assigning distances as nodes are reached
var cornerDistances = corners.Select(c => (c, MakeDistanceGrid(edges, c))).ToDictionary();

Dictionary<int, int> distanceToNearestCorner = new(cornerDistances.Values.First());
foreach (var dict in cornerDistances.Values.Skip(1))
{
    foreach (var (node, distance) in dict)
    {
        distanceToNearestCorner[node] = Math.Min(distanceToNearestCorner[node], distance);
    }
}

var center = distanceToNearestCorner.OrderByDescending(node => node.Value).First();

Console.WriteLine("Center node is {0}, distance {1}", center.Key, center.Value);

// Part 2: orient the grid by fixing the coordinates of lights 1, 2 and 3
//                       18                 9
//           A <-------------------> 1 <--------> B
//           ^                                    ^
//           |                                    |  5
//           |                                    v
//           |                                    3
//           |                                    ^
//        29 |                                    |
//           |                                    |
//           |                                    |  24
//           |                                    |
//           |                                    |
//           v                 27                 v
//           2 <--------------------------------> 

// The bottom-left corner is the corner closest to point 2, and the top-right corner
// is the corner furthest from point 2.
// Let the top-left corner be at (0,0), the top-right corner at (a,0), the bottom-left
// corner at (0,b) and the bottom-right corner at (a,b).

var distancesToNode2 = MakeDistanceGrid(edges, 2);
var cornersByNode2Distance = corners.OrderBy(c => distancesToNode2[c]).ToArray();

var bottomLeft = cornersByNode2Distance[0];
var topLeft = cornersByNode2Distance[1];
var bottomRight = cornersByNode2Distance[2];
var topRight = cornersByNode2Distance[3];

// Ensure that the top-right corner is the one furthest from bottom-left
if (cornerDistances[bottomLeft][topRight] < cornerDistances[bottomLeft][bottomRight])
    (topRight, bottomRight) = (bottomRight, topRight);

if (cornerDistances[bottomLeft][topRight] < cornerDistances[bottomLeft][topLeft])
    (topLeft, topRight) = (topRight, topLeft);

var gridWidth = cornerDistances[bottomLeft][bottomRight] + 1;
var gridHeight = cornerDistances[bottomLeft][topLeft] + 1;

Console.WriteLine("Grid is {0}x{1}", gridWidth, gridHeight);

// The grid is either in the correct orientation, or has the axes swapped.
// * Find the coordinates of points 1 and 3 in this coordinate system
// * If the coordinates of point 3 are less than those of point 1, swap the axes
// * Translate the grid so that point 1 is at (47,30)
// * Verify the translation (point 3 should be at (56,35) and point 2 should be at (29,59))

// For a WxH grid, a point in the top row has distances dTL and dTR such that
//   dTL + dTR = W - 1
// Going down a row adds 1 to dTL and 1 to dTR for a total of 2
//   dTL + dTR = (2 * y) + (W - 1)
// Therefore the y coordinate of a point is
//   y = ((dTL + dTR) - (W - 1)) / 2
//
// The same logic holds for the columns, dTL and dBL, and the grid height:
//   x = ((dTL + dBL) - (H - 1)) / 2
(int, int) GetNodeRelativeCoordinates(int nodeLabel)
{
    var topDistanceSum = cornerDistances[topLeft][nodeLabel] + cornerDistances[topRight][nodeLabel];
    var leftDistanceSum = cornerDistances[topLeft][nodeLabel] + cornerDistances[bottomLeft][nodeLabel];

    var x = (leftDistanceSum - (gridHeight - 1)) / 2;
    var y = (topDistanceSum - (gridWidth - 1)) / 2;

    return (x, y);
}

var (x1, y1) = GetNodeRelativeCoordinates(1);
var (x3, y3) = GetNodeRelativeCoordinates(3);

Console.WriteLine("Point 1 is at ({0},{1})", x1, y1);
Console.WriteLine("Point 3 is at ({0},{1})", x3, y3);

if (x3 > x1 && y3 > y1)
{
    Console.WriteLine("Grid is in the correct orientation");
}
else if (x3 < x1 && y3 < y1)
{
    Console.WriteLine("Grid is in the incorrect orientation: mirror the axes");

    // Swap the axes of the coordinates we have been keeping so far
    (topLeft, bottomRight) = (bottomRight, topLeft);
    (x1, y1) = GetNodeRelativeCoordinates(1);
    (x3, y3) = GetNodeRelativeCoordinates(3);
}
else
{
    throw new Exception("Grid is rotated somehow, incorrect assumption about the bottom left corner?");
}

// The translation of the grid to position the fixed lights correct
var (tx, ty) = (47 - x1, 30 - y1);

Console.WriteLine("Translating grid by ({0},{1})", tx, ty);
Console.WriteLine("Verify point 3 translation: ({0},{1})", 56 - x3, 35 - y3);

var (x, y) = GetNodeRelativeCoordinates(2026);
Console.WriteLine("Node 2026 is at grid coordinates ({0},{1})", x, y);
Console.WriteLine("Node 2026 is at world coordinates ({0},{1})", x + tx, y + ty);