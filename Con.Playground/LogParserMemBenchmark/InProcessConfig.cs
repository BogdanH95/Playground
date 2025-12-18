using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Toolchains.InProcess.NoEmit;

namespace Con.Playground.LogParserMemBenchmark;

    public class InProcessConfig : ManualConfig
    {
        public InProcessConfig()
        {
            //Run benchmarks in-process
            AddJob(
                Job.Default.WithToolchain(InProcessNoEmitToolchain.Instance)
            );
        }
    }
