using BenchmarkDotNet.Attributes;

namespace Con.Playground.Linq;

public class ParallelLinqBenchmark
{
    private IEnumerable<int>? numbers;
    private Lock lockObj;
    private int totalSum;
    
    [GlobalSetup]
    public void Setup()
    {
        numbers = Enumerable.Range(0, 10_000_000).ToArray();
        lockObj = new Lock();
        totalSum = 0;
    }

    [Benchmark]
    public void UnoptimizedBenchmark()
    {
        if(numbers == null) throw new InvalidOperationException();
        
        var sequential = numbers.Where(IsPrime).ToArray();
    }
    
    [Benchmark]
    public void OptimizedBenchmark()
    {
        if(numbers == null) throw new InvalidOperationException();

        var parallel = numbers
            .AsParallel()
            .Where( IsPrime)
            .ToArray();
        
    }
    
    [Benchmark]
    public void ParallelConfigurationBenchmark()
    {
        if(numbers == null) throw new InvalidOperationException();

        // var prallel = 
                numbers
            .AsParallel()
            .WithDegreeOfParallelism(4) // limiting the no of threads to 4
            .AsOrdered()
            .AsUnordered()
            .Where(x => x % 2 == 0)
            // .ForAll(x=> Console.WriteLine($"blabla -> {x}"))
            .ForAll(x =>
            {
                
                lock (lockObj)
                {
                    totalSum += x;
                }
            })
            // .ToArray()
            ;
            ;
        
    }
    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i * i <= n; i++)
        {
            if (n % i == 0) return false;
        }
        return true;
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        numbers = null;
        GC.Collect();
    }

}