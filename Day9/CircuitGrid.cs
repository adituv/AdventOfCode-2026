using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace Day9;

public class CircuitGrid(int width, int height)
{
    private HashSet<(int X, int Y)> _damagedCells = new();
    private readonly char[,] _grid = new char[height, width];

    public int Width => width;
    public int Height => height;

    // Indexer reverses the order of x and y compared to _grid so that the
    // debugger shows _grid in the expected orientation, while keeping
    // code conceptually simpler
    public char this[int x, int y]
    {
        get
        {
            if (x < 0 || x >= width || y < 0 || y >= height)
            {
                // Anything outside the grid is equivalent to an obstruction
                return '#';
            }

            return _grid[y, x];
        }

        set
        {
            if (x < 0 || x >= width || y < 0 || y >= height)
            {
                throw new IndexOutOfRangeException();
            }

            if (_grid[y, x] == '.')
            {
                _damagedCells.Remove((x, y));
            }
            _grid[y, x] = value;
            if (value == '.')
            {
                _damagedCells.Add((x, y));
            }
        }
    }

    public CircuitGrid DeepClone()
    {
        var result = new CircuitGrid(Width, Height);
        Array.Copy(_grid, result._grid, _grid.Length);
        result._damagedCells = [.. _damagedCells];
        return result;
    }

    private TriState CellConnectsUp(int cellX, int cellY)
    {
        return this[cellX, cellY] switch
        {
            '.' => TriState.Maybe,
            'L' or '|' or 'J' => TriState.Yes,
            _ => TriState.No
        };
    }
    
    private TriState CellConnectsDown(int cellX, int cellY)
    {
        return this[cellX, cellY] switch
        {
            '.' => TriState.Maybe,
            'F' or '|' or '7' => TriState.Yes,
            _ => TriState.No
        };
    }
    
    private TriState CellConnectsLeft(int cellX, int cellY)
    {
        return this[cellX, cellY] switch
        {
            '.' => TriState.Maybe,
            '7' or '-' or 'J' => TriState.Yes,
            _ => TriState.No
        };
    }
    
    private TriState CellConnectsRight(int cellX, int cellY)
    {
        return this[cellX, cellY] switch
        {
            '.' => TriState.Maybe,
            'F' or '-' or 'L' => TriState.Yes,
            _ => TriState.No
        };
    }

    private (int X, int Y) FollowSegment(int cellX, int cellY, Direction direction)
    {
        (int X, int Y, Direction Dir) Advance((int X, int Y, Direction Dir) current)
        {
            var (curX, curY, curDir) = current;
            var c = this[curX, curY];

            Direction nextDirection = (c, curDir) switch
            {
                ('-', Direction.Left) => Direction.Left,
                ('-', Direction.Right) => Direction.Right,
                
                ('|', Direction.Up) => Direction.Up,
                ('|', Direction.Down) => Direction.Down,
                
                ('F', Direction.Up) => Direction.Right,
                ('F', Direction.Left) => Direction.Down,
                
                ('7', Direction.Up) => Direction.Left,
                ('7', Direction.Right) => Direction.Down,
                
                ('L', Direction.Down) => Direction.Right,
                ('L', Direction.Left) => Direction.Up,
                
                ('J', Direction.Down) => Direction.Left,
                ('J', Direction.Right) => Direction.Up,
                
                _ => throw new InvalidOperationException($"Invalid direction {curDir} for cell {c}")
            };
            
            var (nextX, nextY) = (curX, curY).Move(nextDirection);
            
            return (nextX, nextY, nextDirection);
        }
        
        (int X, int Y, Direction Dir) state = (cellX, cellY, direction);

        while (this[state.X, state.Y] != '.')
        {
            state = Advance(state);
            if (state.X == cellX && state.Y == cellY)
            {
                throw new Exception("Infinite loop in FollowSegment");
            }
        }

        return (state.X, state.Y);
    }

    public int GetDamagedCellCount()
    {
        return _damagedCells.Count;
    }
    
    public long PrintingTime()
    {
        var basePrintTimes = new Dictionary<char, int>
        {
            { '#', 0 },
            { '|', 2 },
            { '-', 3 },
            { 'F', 5 },
            { '7', 7 },
            { 'L', 11 },
            { 'J', 13 }
        };
        
        long time = 0;
    
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                var baseTime = basePrintTimes.GetValueOrDefault(this[x, y], 0);
                var factor = 1 + y + 1000 * x;

                time += baseTime * factor;
            }
        }

        return time;
    }

    private bool TryRepairCell(int cellX, int cellY)
    {
        var up = CellConnectsDown(cellX, cellY-1);
        var down = CellConnectsUp(cellX, cellY+1);
        var left = CellConnectsRight(cellX-1, cellY);
        var right = CellConnectsLeft(cellX+1, cellY);
        
        if (up == TriState.Yes && down == TriState.Yes || left == TriState.No && right == TriState.No)
        {
            this[cellX, cellY] = '|';
        }
        else if (up == TriState.Yes && left == TriState.Yes || down == TriState.No && right == TriState.No)
        {
            this[cellX, cellY] = 'J';
        }
        else if (up == TriState.Yes && right == TriState.Yes || down == TriState.No && left == TriState.No)
        {
            this[cellX, cellY] = 'L';
        }
        else if (down == TriState.Yes && left == TriState.Yes || up == TriState.No && right == TriState.No)
        {
            this[cellX, cellY] = '7';
        }
        else if (down == TriState.Yes && right == TriState.Yes || up == TriState.No && left == TriState.No)
        {
            this[cellX, cellY] = 'F';
        }
        else if (left == TriState.Yes && right == TriState.Yes || up == TriState.No && down == TriState.No)
        {
            this[cellX, cellY] = '-';
        }
        else
        {
            return false;
        }

        return true;
    }
    
    // Repairs the circuit according to the simple rules in part 1:
    // * Each non-obstruction cell must have exactly two connections
    // * Ignore any cells that would require further logic
    //
    // E.g. consider the grid section
    //   ....
    //   -..-
    //   -JL-
    //
    // The two centre cells in this section must be 7 and F respectively,
    // as otherwise the JL beneath it would not form a circuit.  However,
    // this would count as further logic as it involves checking validity
    // of other cells
    public void SimpleRepair()
    {
        var anyChanged = true;

        while (anyChanged)
        {
            anyChanged = false;
            List<(int X, int Y)> damagedCells = [.. _damagedCells];
            
            foreach (var (x, y) in damagedCells)
            {
                anyChanged |= TryRepairCell(x,y);
            }
        }
    }
    
    // Extend existing segments so that they are unable to create a cycle
    public void ExtendSegments()
    {
        var damagedCellCount = int.MaxValue;

        while (damagedCellCount != _damagedCells.Count)
        {
            damagedCellCount = _damagedCells.Count;
            List<(int X,int Y)> damagedCells = [.. _damagedCells];
            foreach (var (x, y) in damagedCells)
            {
                (int X, int Y, Direction Dir) state;
                
                // Temporarily block off the other end of the connected segment to prevent loops from forming
                
                // This should maybe be an enumeration of connected cells, but it doesn't really matter.
                // In a valid grid, a damaged cell can be connected to at most two other segments,
                // and if it is connected to two, it will be filled without considering the other end of the segment.
                // The only time this matters is if the cell is connected to exactly one segment.
                if (CellConnectsDown(x, y - 1) == TriState.Yes)
                {
                    state = (x, y - 1, Direction.Up);
                }
                else if (CellConnectsUp(x, y + 1) == TriState.Yes)
                {
                    state = (x, y + 1, Direction.Down);
                }
                else if (CellConnectsRight(x - 1, y) == TriState.Yes)
                {
                    state = (x - 1, y, Direction.Left);
                }
                else if (CellConnectsLeft(x + 1, y) == TriState.Yes)
                {
                    state = (x + 1, y, Direction.Right);
                }
                else
                {
                    // No adjacent segments
                    continue;
                }

                var otherEnd = FollowSegment(state.X, state.Y, state.Dir);

                Debug.Assert(this[otherEnd.X, otherEnd.Y] == '.');
                
                // Temporarily block the segment so that no loop forms with it
                this[otherEnd.X, otherEnd.Y] = '#';
                
                // _damagedCells updated in here if anything is repaired
                TryRepairCell(x, y);
                
                if (otherEnd != (x, y))
                {
                    // This should only happen if this is the last damaged cell.
                    // Don't undo our work!

                    this[otherEnd.X, otherEnd.Y] = '.';
                }
            }
        } 
    }
    
    public static CircuitGrid Parse(string input)
    {
        Regex inputRegex = new Regex(@"^[\.#FL7J|-]+$", RegexOptions.AnyNewLine | RegexOptions.Multiline);
        var matches = inputRegex.Matches(input);
        int height = matches.Count;
        if (height <= 0)
        {
            throw new InvalidDataException();
        }

        int width = matches[0].Value.Length;
        var result = new CircuitGrid(width, height);

        for (int y = 0; y < height; y++)
        {
            Match m = matches[y];
            for (int x = 0; x < width; x++)
            {
                result[x, y] = m.Value[x];
            }
        }

        return result;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();

        for (int j = 0; j < Height; j++)
        {
            var row = new char[Width];

            for (int i = 0; i < Width; i++)
            {
                row[i] = this[i, j];
            }

            sb.AppendLine(new string(row));
        }

        return sb.ToString();
    }
}