namespace Problems.DP.Problems;

public static class MinCostToClimbStairs
{
    
    /*
     * You are given an integer array cost where cost[i] is the cost of ith step on a staircase.
     * Once you pay the cost, you can either climb one or two steps.
     *
     * Find minimal cost or climbing the stairs.
     */
    public static int Solve(List<int> stairs )
    {
        // [1, 100, 1, 1, 1, 100, 1, 1, 100, 1];
        
        //You can take 1 or 2 steps. 
        int cost = 0; // initial cost
        
        // Doing in reverse because using the min from the start can be misleading
        for (int i = stairs.Count -1; i >= 0; i--)
        {
            var cheaper = int.Min(stairs[i], stairs[i - 1]);
            cost += int.Min(stairs[i], stairs[i-1]);
            
            if (cheaper == stairs[i - 1]) i--;
        }
        
        return cost;
    }
}