using System.Collections.Frozen;
using System.Collections.ObjectModel;
using BenchmarkDotNet.Attributes;

namespace Con.Playground.Collections.ReadOnlyVsFrozen;

[MemoryDiagnoser]
public class ReadOnlyDictVsFrozenDictBenchmark
{
    private const int CollectionSize = 10_000_000;
    private Dictionary<int, string>? _data;
    private ReadOnlyDictionary<int, string>? _readOnlyDictionary;
    private FrozenDictionary<int,string>? _frozenDictionary;
    private int[]? _randomAccessIndices;

    [GlobalSetup]
    public void Setup()
    {
        _data = new Dictionary<int, string>(CollectionSize);
        for (int i = 0; i < CollectionSize; i++)
        {
            _data[i] = $"Item {i}";
        }

        var random = new Random();
        _randomAccessIndices = Enumerable.Range(0, CollectionSize)
            .OrderBy(_=>random.Next())
            .Take(3_000_000)
            .ToArray();
        _readOnlyDictionary = new ReadOnlyDictionary<int, string>(_data);
        _frozenDictionary = _data.ToFrozenDictionary();
    }

    [Benchmark]
    public void InitializeReadOnlyDictionary()
    {
        if(_data == null) throw new InvalidOperationException("_data is null");
        
        var readOnlyDictionary = new ReadOnlyDictionary<int, string>(_data);
        var size = readOnlyDictionary.Count;
    }
    
    [Benchmark]
    public void InitializeFrozenDictionary()
    {
        if(_data == null) throw new InvalidOperationException("_data is null");
        
        var readOnlyDictionary = _data.ToFrozenDictionary();
        var size = readOnlyDictionary.Count;
    }

    [Benchmark]
    public void RandomReadFromReadOnlyDictionary()
    {
        if(_readOnlyDictionary == null || _randomAccessIndices == null) throw new InvalidOperationException(" null");

        foreach (var index in _randomAccessIndices)
        {
            var read = _readOnlyDictionary[index];
        }
    }
    
    [Benchmark]
    public void RandomReadFromFrozenDictionary()
    {
        if(_frozenDictionary == null || _randomAccessIndices == null) throw new InvalidOperationException(" null");

        foreach (var index in _randomAccessIndices)
        {
            var read = _frozenDictionary[index];
        }
    }

    [IterationCleanup]
    public void Cleanup()
    {
        GC.Collect();
    }

}