namespace Day9;

public static class ExtensionMethods
{
    public static (int X, int Y) Move(this (int X, int Y) position, Direction direction)
    {
        var (x, y) = position;

        return direction switch
        {
            Direction.Up => (x, y - 1),
            Direction.Down => (x, y + 1),
            Direction.Left => (x - 1, y),
            Direction.Right => (x + 1, y),
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
        };
    }
}