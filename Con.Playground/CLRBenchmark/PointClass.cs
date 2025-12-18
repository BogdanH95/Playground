namespace Con.Playground.CLRBenchmark;

public class PointClass : IEquatable<PointClass>, IComparable<PointClass>
{
    public int X { get; set; }
    public int Y { get; set; }

    public bool Equals(PointClass? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return X == other.X && Y == other.Y;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((PointClass)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }

    public int CompareTo(PointClass? other)
    {
        if (ReferenceEquals(this, other)) return 0;
        if (other is null) return 1;
        var xComparison = X.CompareTo(other.X);
        if (xComparison != 0) return xComparison;
        return Y.CompareTo(other.Y);
    }
}

