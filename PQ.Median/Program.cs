using System.Linq.Expressions;

List<int> input = [12, 4, 5, 3, 8, 7];

//Store the lowest half of the current list => peek returns lower value => store priority = -value
var lows = new PriorityQueue<int, int>();
//Store the highest side of the current list => peek returns lower value => store priority = value
var highs = new PriorityQueue<int, int>(); //To hold the highest value, store priority as -value 
var medians = new List<double>();

//Priority queues op
// Dequeue - Removes the element with the lowest priority
// Enqueue - Adds an element with specified priority to the queue
//Peek - Retrieves the element with the lowest priority

//Median, is the midpoint value of the data set for which an equal number of integers are less than and greater than the value.
//Objective,  hold the two sides in two separate queues, balancing them as you go 

foreach (var num in input)
{
    //First element in the lows
    if (lows.Count == 0 || num <= lows.Peek())
    {
        //Add priority = -val because in the lower side we need to keep track of highest element [3 4 5 12 ] => lows = [3, 4] highs = [5 12]
        lows.Enqueue(num, -num);
    }
    else
    {
        highs.Enqueue(num, num);
    }

    //REBALANCING
    //[12 4 5] will add  to lows [(12 -12) (4 -4) (5 -5)] and to highs [ ]. We need to rebalance
    if (lows.Count - highs.Count > 1)
    {
        var move = lows.Dequeue();
        highs.Enqueue(move, move); // keeping (12, 12) we need lowest because that's the closest to the middle (median)
    }

    if (highs.Count - lows.Count > 1)
    {
        var move = highs.Dequeue();
        lows.Enqueue(move,
            -move); // keeping (12, -12) we need highest because that's the closest to the middle (median)
    }

    //Balanced. Now find the median
    if (lows.Count == highs.Count)
    {
        medians.Add((lows.Peek() + highs.Peek()) / 2.0);
    }
    else if (lows.Count > highs.Count)
    {
        medians.Add(lows.Peek());
    }
    else
    {
        medians.Add(highs.Peek());
    }

}

void WriteToConsole()
{
    Console.WriteLine();
    Console.Write($"Lows");
    while (lows.Count > 0)
    {
        lows.TryDequeue(out int element, out int priority);
        Console.Write($"({element},  {priority})");
    }

    Console.WriteLine();
    Console.Write($"Highs: ");
    while (highs.Count > 0)
    {
        highs.TryDequeue(out int element, out int priority);
        Console.Write($"({element},  {priority}), ");
    }

    Console.WriteLine();

    Console.Write($"Medians: ");
    var mediansText = String.Join(" | ", medians.Select(x => x.ToString("F1")));
    Console.Write(mediansText);
}

Console.ReadKey();