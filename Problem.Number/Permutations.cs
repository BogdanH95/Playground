namespace Problem.Number;

public class Permutations
{
    /*
     * Complete the 'formingMagicSquare' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts 2D_INTEGER_ARRAY s as parameter.
     * 5 3 4
     * 1 5 8
     * 6 4 2
     */
    public static int FormingMagicSquare(List<List<int>> square)
    {
        List<int> numbers = [1, 2, 3, 4, 5, 6, 7, 8, 9];
        var minCost = int.MaxValue;

        foreach (var perm in GetPermutations(numbers, 9))
        {
            if (isMagicSquare(perm))
            {
                var cost = GetCostToTransform(square, perm);
                if (cost < minCost)
                {
                    minCost = cost;
                }
            }
        }

        return minCost;
    }

    private static int GetCostToTransform(List<List<int>> square, List<int> perm)
    {
        var cost = 0;
        for (var i = 0; i < 9; i++)
        {
            cost += Math.Abs(square[i / 3][i % 3] - perm[i]);
        }

        return cost;
    }

    private static bool isMagicSquare(List<int> grid)
    {
        Console.WriteLine(string.Join(", ", grid));
        var magicNumber = 15;
        // 0 1 2
        // 3 4 5
        // 6 7 8
        if (grid[4] != 5)
        {
            return false;
        }

        //rows
        for (var i = 0; i < 3; i++)
        {
            if (grid[3 * i] + grid[3 * i + 1] + grid[3 * i + 2] != magicNumber)
            {
                return false;
            }
        }

        //Cols
        for (var i = 0; i < 3; i++)
        {
            if (grid[i] + grid[i + 3] + grid[i + 6] != magicNumber)
            {
                return false;
            }
        }

        if (grid[2] + grid[4] + grid[6] != magicNumber)
        {
            return false;
        }

        if (grid[0] + grid[4] + grid[8] != magicNumber)
        {
            return false;
        }

        return true;
    }

    private static IEnumerable<List<int>> GetPermutations(List<int> numbers, int k)
    {
        if (k == 1)
        {
            return numbers.Select(x => new List<int> { x });
        }

        return GetPermutations(numbers, k - 1)
            .SelectMany(list => numbers.Where(n => !list.Contains(n))
                , (list, x) => list.Concat(new List<int> { x }).ToList());
    }
}