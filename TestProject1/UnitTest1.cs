namespace TestProject1;

public class Tests
{
    [Test]
    public void Tickets()
    {
        var result = TicketsRecursive.WaitingTime([2, 6, 3, 4, 5], 2);
        var result2 = TicketsOptim.TimeRequiredToBuy([2, 6, 3, 4, 5], 2);
        Assert.That(result, Is.EqualTo(result2));
    }

    [Test]
    public void RunningMedian()
    {
        List<int> list = [12, 4, 5, 3, 8, 7];
        List<double> result = RunningMediamBF.runningMedianBruteForce(list);
        List<double> resultq = RunningMedianQQ.runningMedian(list);

    }


    public class TicketsRecursive
    {
        public static int WaitingTime(List<int> tickets, int p)
        {
            var alexNeeds = tickets[p];
            var time = 0;
            time += p + 1;
            for (int i = 0; i <= p; i++)
            {
                tickets[i] -= 1;
            }

            if (tickets[..p].Contains(0))
            {
                tickets.RemoveAll(x => x == 0);
            }

            alexNeeds--;
            return ComputeFullCyclesRecursively(time, tickets, alexNeeds, 0);
        }

        private static int ComputeFullCyclesRecursively(int time, List<int> tickets, int ticketsNeeded,
            int totalTicketsBought)
        {
            var minRemaining = (tickets.Min() - totalTicketsBought);
            time += tickets.Count * minRemaining;
            totalTicketsBought += minRemaining;
            int indexOfMin;
            var min = tickets.Min();
            do
            {
                indexOfMin = tickets.IndexOf(min);

                if (indexOfMin != -1)
                    tickets.RemoveAt(indexOfMin);

            } while (indexOfMin >= 0); // :)

            switch (ticketsNeeded - totalTicketsBought)
            {
                case 0: return time;
                case > 0: return ComputeFullCyclesRecursively(time, tickets, ticketsNeeded, totalTicketsBought);
                case < 0: return time - Math.Abs(ticketsNeeded) * tickets.Count;
            }
        }
    }

    public class TicketsOptim
    {
        public static int TimeRequiredToBuy(List<int> tickets, int alexIndex)
        {
            int time = 0;
            int alexTickets = tickets[alexIndex];

            for (int i = 0; i < tickets.Count; i++)
            {
                if (i <= alexIndex)
                    time += Math.Min(tickets[i], alexTickets);
                else
                    time += Math.Min(tickets[i], alexTickets - 1);
            }

            return time;
        }
    }

    class RunningMediamBF
    {

        /*
         * Complete the 'runningMedian' function below.
         *
         * The function is expected to return a DOUBLE_ARRAY.
         * The function accepts INTEGER_ARRAY a as parameter.
         */

        public static List<double> runningMedianBruteForce(List<int> a)
        {
            //12, 4, 5, 3, 8 , 7, 
            List<double> result = new List<double>([a[0]]);
            // median running..
            for (var i = 2; i <= a.Count; i++)
            {
                var aa = Median(a[..i]);
                result.Add(aa);
            }

            return result.ToList();
        }

        private static double Median(List<int> a)
        {
            // 4, 5, 12
            a.Sort();
            if (a.Count() % 2 == 0)
            {
                //even => 4, 6 , 10 
                // want the arithmetic of : [2,3], [3,4], [5,6] but 0 based index would be 1,2 ? [0,1, 2,3, ,4,5,6,7, 3.5 ] Count 8. 8/2=4 => 3,4 Count/2 & count/2 -1
                return ((double)a.ElementAt(a.Count() / 2) + (double)a.ElementAt(a.Count() / 2 - 1)) / (double)2;

            }

            //odd
            //[4, 5, 12 ] count 3 => 3/2 = 1.5 int(1.5) => 1, a[1] = 2 
            return (double)a.ElementAt((int)a.Count() / 2);
        }

    }

    class RunningMedianQQ
    {
        public static List<double> runningMedian(List<int> a)
        {
            var lowers = new PriorityQueue<int, int>(); // simulate max-heap by negative priority
            var highers = new PriorityQueue<int, int>(); // min-heap
            var medians = new List<double>();

            // median running..
            foreach (int num in a)
            {
                // Add number to appropriate heap
                if (lowers.Count == 0 || num <= lowers.Peek())
                    lowers.Enqueue(num, -num); // store negative priority to make it a max-heap
                else
                    highers.Enqueue(num, num); // min-heap uses value as priority

                // Rebalance so counts differ by at most 1
                if (lowers.Count - highers.Count > 1)
                {
                    int moved = lowers.Dequeue(); // remove the max from lowers
                    highers.Enqueue(moved, moved); // push into highers with priority = value
                }
                else if (highers.Count - lowers.Count > 1)
                {
                    int moved = highers.Dequeue(); // remove the min from highers
                    lowers.Enqueue(moved, -moved); // push into lowers with negative priority
                }

                // Compute median
                if (lowers.Count == highers.Count)
                {
                    // both non-empty if we have at least one element
                    medians.Add((lowers.Peek() + highers.Peek()) / 2.0);
                }
                else if (lowers.Count > highers.Count)
                {
                    medians.Add(lowers.Peek());
                }
                else
                {
                    medians.Add(highers.Peek());
                }
            }

            return medians;
        }
    }
}
