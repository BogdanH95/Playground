using BenchmarkDotNet.Attributes;

namespace Con.Playground.CLRBenchmark;

[MemoryDiagnoser]
public class ClrBenchmark
{
    private const int NumPoints = 1_000_000;

    [Benchmark]
    public void ClassTest()
    {
        var points = new PointClass[NumPoints];
        for (var i = 0; i < NumPoints; i++)
        {
            points[i] = new PointClass { X = i, Y = i };
        }
    }

    [Benchmark]
    public void StructTest()
    {
        var points = new PointStruct[NumPoints];
        for (var i = 0; i < NumPoints; i++)
        {
            points[i] = new PointStruct { X = i, Y = i };
        }
    }
    
    [Benchmark]
    public void RecordTest()
    {
        var points = new PointRecord[NumPoints];
        for (var i = 0; i < NumPoints; i++)
        {
            points[i] = new PointRecord(i, i);
        }
    }
}