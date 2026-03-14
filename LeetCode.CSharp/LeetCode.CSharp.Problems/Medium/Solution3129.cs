namespace LeetCode.CSharp.Problems.Medium;

public class Solution3129
{
    public int NumberOfStableArrays(int zero, int one, int limit)
    {
        var modulus = 1_000_000_007L;

        var zeroEndingVariants = new long[zero + 1, one + 1];
        var oneEndingVariants = new long[zero + 1, one + 1];

        var sumZero = new long[zero + 1, one + 1];
        var sumOne = new long[zero + 1, one + 1];

        for (var i = 1; i <= Math.Min(zero, limit); i++)
        {
            zeroEndingVariants[i, 0] = 1;
        }
        for (var j = 1; j <= Math.Min(one, limit); j++)
        {
            oneEndingVariants[0, j] = 1;
        }

        for (var i = 1; i <= zero; i++)
        {
            for (var j = 1; j <= one; j++)
            {
                for (var k = 1; k <= limit; k++)
                {
                    if (i - k >= 0)
                    {
                        zeroEndingVariants[i, j] = (zeroEndingVariants[i, j] + oneEndingVariants[i - k, j]) % modulus;
                    }
                    if (j - k >= 0)
                    {
                        oneEndingVariants[i, j] = (oneEndingVariants[i, j] + zeroEndingVariants[i, j - k]) % modulus;
                    }
                }
            }
        }

        return (int)((zeroEndingVariants[zero, one] + oneEndingVariants[zero, one]) % modulus);
    }
}
