using Microsoft.Diagnostics.Tracing.Parsers.ClrPrivate;

namespace Con.Playground.DataProcessor;

public class SimpleDataProcessor
{
    public void ProcessData()
    {
        for (int i = 0; i < 1_000_000; i++)
        {
            var data = GenerateData(i);
            var result = ProcessItem(data);
        }
    }

    private string GenerateData(int id)
    {
        return new string('A', id % 1000);
    }
    
    private string ProcessItem(string data)
    {
        return data.ToUpper();
    }
}