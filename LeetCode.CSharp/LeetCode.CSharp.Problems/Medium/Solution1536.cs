namespace LeetCode.CSharp.Problems.Medium;

public class Solution1536
{
    public int MinSwaps(int[][] grid)
    {
        var swapCounter = 0;
        var dimension = grid.Length;
        var endZeros = GridToEndZerosCount(grid);
        for (var i = 0; i < dimension; i++)
        {
            if (endZeros[i] >= dimension - i - 1)
            {
                continue;
            }
            else
            {
                for (var j = i + 1; j < dimension; j++)
                {
                    if (endZeros[j] >= dimension - i - 1)
                    {
                        for (int k = j; k > i; k--)
                        {
                            (endZeros[k], endZeros[k - 1]) = (endZeros[k - 1], endZeros[k]);
                            swapCounter++;
                        }
                        break;
                    }
                    if (j == dimension - 1)
                    {
                        return -1;
                    }
                }
            }
        }
        return swapCounter;
    }

    private static int[] GridToEndZerosCount(int[][] grid)
    {
        var endZeros = new int[grid.Length];
        for (var i = 0; i < grid.Length; i++)
        {
            var counter = 0;
            for (var j = grid.Length - 1; j >= 0; j--)
            {
                if (grid[i][j] == 0)
                {
                    counter++;
                }
                else
                {
                    break;
                }
            }
            endZeros[i] = counter;
        }
        return endZeros;
    }
}
