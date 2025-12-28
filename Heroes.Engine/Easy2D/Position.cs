using Heroes.Engine.Core;

namespace Heroes.Engine.Easy2D;

public struct Position : IPosition, IEquatable<Position>
{
    public int X { get; set; }
    public int Y { get; set; }
    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }

    public bool Equals(Position other)
        => X == other.X && Y == other.Y;

    public override bool Equals(object? obj)
        => obj is Position other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(X, Y);

    public static bool operator ==(Position left, Position right) => left.Equals(right);

    public static bool operator !=(Position left, Position right) => !left.Equals(right);
}
