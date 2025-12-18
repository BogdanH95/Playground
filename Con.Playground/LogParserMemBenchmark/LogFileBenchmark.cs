using BenchmarkDotNet.Attributes;

namespace Con.Playground.LogParserMemBenchmark;

[MemoryDiagnoser]
[Config(typeof(InProcessConfig))]
public class LogFileBenchmark
{
    private const string FilePath = "large-log-file.txt";
    private readonly LogFileProcessorOld _fileProcessorOld = new LogFileProcessorOld();
    private readonly LogFileProcessorNew _fileProcessorNew = new LogFileProcessorNew();

    [Benchmark]
    public async Task ProcessBufferOld()
    {
        await _fileProcessorOld.ProcessLogFileAsync(FilePath);
    }
    
    [Benchmark]
    public async Task ProcessBufferNew()
    {
        await _fileProcessorNew.ProcessLogFileAsync(FilePath);
    }
}
