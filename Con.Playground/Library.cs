using System.Text.Json;

namespace Con.Playground;

internal class ServiceLibrary(HttpClient httpClient)
{
    public async Task<List<LibraryModel>> GetLibraries()
    {
        var response = await httpClient.GetAsync("https://www.google.com/");
        response.EnsureSuccessStatusCode();
            
        var contentStream = await response.Content.ReadAsStreamAsync();
        var libraries = await JsonSerializer .DeserializeAsync < List<LibraryModel>>(contentStream);
        return libraries ?? throw new InvalidOperationException("libraries made boom");
    }
}

public class LibraryModel
{
    public required string Isbn { get; set; }

    public async Task SomethingAsync()
    {
        var arr = Enumerable.Range(0, 1000).ToArray();
        
        Span<int> span = arr.AsSpan();
        
        //Immutable, good for parsing data
        ReadOnlySpan<int> readOnlySpan = span;
        
        //heap allocated
        Memory<int> memory = arr.AsMemory();
        
        span.Reverse();
        span.Sort((a,b) =>  b-a);
        
        foreach (var item in span)
        {
            Console.WriteLine(item);
        }
    }
}