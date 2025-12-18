using BenchmarkDotNet.Attributes;

namespace Con.Playground.Collections;

/*
 *List<T>
 *
 * Backed: Dynamic Array
 * Resize: Double size of backing array (Use Capacity)
 * Good: use Capacity | for frequent read sequentially / append operations
 * Bad: for frequent random insert & delete (R: LinkedList<>)
 *      | Resizing in large datasets cause GC pressure
 *
 * Dictionary<TKey, TValue>
 * Backed: HashTable, each key is hashed, hash determines the bucket
 *      when colision happens, .net uses chaining ( storing multiple elements using a linked list ) 
 * Resize: doubles the number of buckets and rehashes all keys
 * Good: O(1) for insertion deletions lookup | scales well with large datasets when key distribution is balanced 
 * Bad: poor hashing -> high collision -> O(n) | Resizing is expensive 
 *
 * Queue<T>
 * Backed: Circular buffer 
 * Resize: wraps around | resized like List<>
 * Good: FIFO O(1)
 * Bad: No random access| resizing O(n)
 *
 * PriorityQueue<> -> Quaternary min-heap. Does not guarantee FIFO for same priority elements
 *
 * Stack<T>
 * Backed: Array
 * Resize: O(n) 
 * Good: O(1) Push Pop | LIFO (undo / parsing)
 * Bad: No random access | resizing is O(n)
 *
 * HashSet<T> ( similas with Dictionary but only stores keys)
 * Backed: HashTable 
 * Resize: doubles, rehashes keys
 * Good: guarantees unique keys, O(1) lookup insertion deletion
 * Bad:poor hashing will degrade performance, iteration order not guaranteed
 *
 * SortedSet<T>
 * Backed: Self Balancing binary search tree 
 * Resize:
 * Good: O(logn) lookup insertion deletion | enforces uniqueness and sorting 
 * Bad: Avoid when sorting is not required use HashSet
 *
 * HybridSet<T>
 * Combining List with HashSet or Dictionary can give best of both worlds
 * HybridSet maintains both a List for ordered access and a HashSet for fast membership checks
 *  (added complexity for managing two structures in sync)
 */
[MemoryDiagnoser]
public class CollectionBenchmark
{
    private const int NumElements = 1_000_000;

    private List<int>? _list;
    private Dictionary<int, int>? _dictionary;
    private Queue<int>? _queue;
    private Stack<int>? _stack;
    private HashSet<int>? _set;
    private SortedSet<int>? _sortedSet;

    private int _nextElement;

    [GlobalSetup]
    public void CollectionSetup()
    {
        _list = new List<int>();
        _dictionary = new Dictionary<int, int>();
        _queue = new Queue<int>();
        _stack = new Stack<int>();
        _set = new HashSet<int>();
        _sortedSet = new SortedSet<int>();

        for (int i = 0; i < NumElements; i++)
        {
            _list.Add(i);
            _dictionary.Add(i, i);
            _queue.Enqueue(i);
            _stack.Push(i);
            _set.Add(i);
            _sortedSet.Add(i);
        }

        _nextElement = NumElements;
    }
//insertion
    [Benchmark]
    public void ListAdd() => _list!.Add(_nextElement++);

    [Benchmark]
    public void DictionaryAdd() => _dictionary!.Add(_nextElement, _nextElement++);

    [Benchmark]
    public void QueueAdd() => _queue!.Enqueue(_nextElement++);
    
    [Benchmark]
    public void StackAdd() => _stack!.Push(_nextElement++);

    [Benchmark]
    public void HashSetAdd() => _set!.Add(_nextElement++);

    [Benchmark]
    public void SortedSetAdd() => _sortedSet!.Add(_nextElement++);
    
    //lookup
    [Benchmark]
    public void ListLookup() => _ = _list![NumElements - 1];

    [Benchmark]
    public void DictionaryLookup() => _ = _dictionary![NumElements -1];

    [Benchmark]
    public void QueueLookup() => _ = _queue!.Dequeue();
    
    [Benchmark]
    public void StackLookup() => _ =_stack!.Pop();

    [Benchmark]
    public void HashSetLookup() => _ =_set!.Contains(NumElements -1);

    [Benchmark]
    public void SortedSetLookup() => _ =_sortedSet!.Contains(NumElements -1 );
    
    //Cleanup after each iteration 
    [IterationCleanup]
    public void CleanupAfterIteration()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    [GlobalCleanup]
    public void GlobalCleanup()
    {
        _list = null;
        _dictionary = null;
        _queue = null;
        _stack = null;
        _set = null;
        _sortedSet = null;
        
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }
    

}