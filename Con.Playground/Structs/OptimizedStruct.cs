using System.Runtime.InteropServices;

namespace Con.Playground.Structs;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public class OptimizedStruct
{
    public int X;
    public int Y;
}