using System.Text;

namespace Con.Playground.LogParserMemBenchmark;

public class LogFileProcessorOld
{
    private const int BufferSize = 8192; // 8kb buffer size 

    public async Task ProcessLogFileAsync(string filePath)
    {
        byte[] buffer = new byte[BufferSize];
        
        await using FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite);

        while (true)
        {
            int bytesRead = await fileStream.ReadAsync(buffer);
            
            if (bytesRead == 0) break;
            
            string content = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            string timestamp = content.Substring(0, 10);
            Console.WriteLine($"Timestamp (Old):{timestamp})");

            //modify the buffer (allocates new array             
            byte[] modifiedBuffer = ModifyBufferOld(buffer, buffer.Length);
            await fileStream.WriteAsync(buffer, 0, modifiedBuffer.Length);
        }
    }
    

    private byte[] ModifyBufferOld(Span<byte> buffer, int length)
    {
        byte[] newBuffer = new byte[length];
        
        for (int i = 0; i < length; i++)
        {
            newBuffer[i] = (byte)(buffer[i] ^ 0xFF); // bitwise XOR with 0xFF (flip bits)
        }
        
        return newBuffer;
    }
}