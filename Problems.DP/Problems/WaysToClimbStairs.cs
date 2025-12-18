namespace Problems.DP.Problems;

public static class WaysToClimbStairs
{
    
    /*
     * You are climbing a staircase. It takes n steps to reach the top.
     * Each time you can climb either 1 or 2 steps. In how many distinct way can you climb to the top?
     */
    public static int Solve(int n)
    {
        //Reverse traversing an array of steps and finding out how many possbile ways to climb
        int one = 1, two = 1; // last 2 steps => only one way to finish from there
        
        for (int i = 0; i <= n-2; i++)
        {
            var aux = two;
            two = one;
            one = aux + two;
        }
        return one;
    }
}