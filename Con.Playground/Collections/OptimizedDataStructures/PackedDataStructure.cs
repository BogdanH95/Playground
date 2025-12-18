namespace Con.Playground.Collections.OptimizedDataStructures;

public class PackedDataStructure
{
    //value type, stored contiguously in memory, when accessing an element
    // surrounding elements are likely brought into the cache
    private PackedData[]? _data;

    public PackedDataStructure(int size)
    {
        _data = new PackedData[size];
    }

    public PackedData GetItems(int index)
    {
        return _data[index];
    }

}

public struct PackedData
{
    public int Id;
    public float Value;
}