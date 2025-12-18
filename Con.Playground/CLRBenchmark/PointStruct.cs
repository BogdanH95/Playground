using System.Runtime.InteropServices;

namespace Con.Playground.CLRBenchmark;

public struct PointStruct
{
    public int X;
    public int Y;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct PointStructSequential
{
    public int X;
    public int Y;
}

