using System.Text;

namespace Con.Playground.LogParserMemBenchmark;

public class LogFileProcessorNew
{
    private const int BufferSize = 8192; // 8kb buffer size 

    public async Task ProcessLogFileAsync(string filePath)
    {
        Memory<byte> buffer = new byte[BufferSize];
        
        await using FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite);

        while (true)
        {
            int bytesRead = await fileStream.ReadAsync(buffer);
            
            if (bytesRead == 0) break;
            
            //Pass the buffer to a non-async method that works with ReadOnlySpan<byte>
            ProcessBuffer(buffer.Slice(0, bytesRead).Span);
            
            // writing modified data back to the file
            await fileStream.WriteAsync(buffer.Slice(0, bytesRead));
        }
    }

    private void ProcessBuffer(Span<byte> buffer)
    {
        ReadOnlySpan<byte> readOnlySpan = buffer;
        string timestamp = Encoding.UTF8.GetString(readOnlySpan.Slice(0, 10));
        Console.WriteLine($"Timestamp (new): {timestamp}");

        //Modify buffer in-place using Span.byte
        ModifyBuffer(buffer);
    }

    private void ModifyBuffer(Span<byte> buffer)
    {
        for (int i = 0; i < buffer.Length; i++)
        {
            buffer[i] ^= 0xFF; // bitwise XOR with 0xFF (flip bits)
        }
    }
}