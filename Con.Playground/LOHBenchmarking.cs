using System.Runtime;
using BenchmarkDotNet.Attributes;

namespace Con.Playground;

public class LOHBenchmarking
{
    public class LOHTest
    {
        private const int LargeObjectSize = 90_000;

        [Benchmark]
        public void AllocateWithoutCompaction()
        {
            for (int i = 0; i < 1000; i++)
            {
                byte[] largeArray = new byte[LargeObjectSize];
                var a = largeArray.Length;
                
            }
        }
        [Benchmark]
        public void AllocateWithCompaction()
        {
            for (int i = 0; i < 1000; i++)
            {
                byte[] largeArray = new byte[LargeObjectSize];
                var a = largeArray.Length;
            }
            GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
            GC.Collect();
        }
    }
}