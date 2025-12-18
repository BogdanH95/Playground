using BenchmarkDotNet.Running;
using Con.Playground.Collections.ReadOnlyVsFrozen;
using Con.Playground.Linq;

var summary = BenchmarkRunner.Run<ParallelLinqBenchmark>();

return;












// using BenchmarkDotNet.Running;
// using Con.Playground.CLRBenchmark;
//
// BenchmarkRunner.Run<ClrBenchmarkWithLoopUnrolling>();
// var date = new DateOnly(1,1,2001);
// Console.ReadKey();
// return;

//
// const string path = "large-log-file.txt";
// if (!File.Exists(path))
// {
//     await InitializeLogFileAsync(path, 100_000);
// }
//
// BenchmarkRunner.Run<LogFileBenchmark>();
//
// var summary = BenchmarkRunner.Run<LogFileBenchmark>();
//
// Console.ReadKey();
// return;
//
//
// async Task InitializeLogFileAsync(string filePath, int lineCount)
// {
//     await using var writer = new StreamWriter(filePath);
//
//     for (var i = 0; i < lineCount; i++)
//     {
//         await writer.WriteLineAsync($"2025-11-18 21:30:05 Log entry number {i}");
//         
//         if (i > 0 && i % 1000 == 0)
//         {
//             await writer.FlushAsync();
//         }
//     }
// }