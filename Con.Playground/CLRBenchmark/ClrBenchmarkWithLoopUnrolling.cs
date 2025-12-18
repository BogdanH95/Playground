using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;

namespace Con.Playground.CLRBenchmark;

[MemoryDiagnoser]
public class ClrBenchmarkWithLoopUnrolling
{
    private const int NumPoints = 1_000_000;

    [Benchmark]
    public void ClassBenchmark()
    {
        var points = new PointClass[NumPoints];
        for (var i = 0; i < NumPoints; i++)
        {
            points[i] = new PointClass { X = i, Y = i };
        }
    }   

    [Benchmark]
    public void Structbenchmark()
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
    
    [Benchmark]
    public void StructWithUnrollingBenchmark()
    {
        var points = new PointStruct[NumPoints];
        var i = 0;
        for (; i < NumPoints - 3; i+= 4)
        {
            points[i] = new PointStruct { X = i, Y = i };
            points[i+1] = new PointStruct { X = i+1, Y = i+1 };
            points[i+2] = new PointStruct { X = i+2, Y = i+2 };
            points[i+3] = new PointStruct { X = i+3, Y = i+3 };
        }
        
        //handle remaining operations
        for (; i < NumPoints; i++)
        {
            points[i] = new PointStruct { X = i, Y = i };
        }
    }

    [Benchmark]
    public void StructWithUnrollingAndSequentialLayaoutBenchmark()
    {
        var points = new PointStructSequential[NumPoints];
        var i = 0;
        for (; i < NumPoints - 3; i+= 4)
        {
            points[i] = new PointStructSequential { X = i, Y = i };
            points[i+1] = new PointStructSequential { X = i+1, Y = i+1 };
            points[i+2] = new PointStructSequential { X = i+2, Y = i+2 };
            points[i+3] = new PointStructSequential { X = i+3, Y = i+3 };
        }
        
        //handle remaining operations
        for (; i < NumPoints; i++)
        {
            points[i] = new PointStructSequential { X = i, Y = i };
        }
    }
}