namespace LeetCode.CSharp.Problems.Easy;

public class Solution1582
{
    public int NumSpecial(int[][] mat)
    {
        var specialCount = 0;
        var unitsInRows = new int[mat.Length];
        var unitsInColumns = new int[mat.First().Length];
        for (int i = 0; i < mat.Length; i++)
        {
            for (int j = 0; j < mat[i].Length; j++)
            {
                if (mat[i][j] == 1)
                {
                    unitsInRows[i]++;
                    unitsInColumns[j]++;
                }
            }
        }
        for (int i = 0; i < mat.Length; i++)
        {
            if (unitsInRows[i] == 1)
            {
                for (int j = 0; j < mat[i].Length; j++)
                {
                    if (mat[i][j] == 1 && unitsInColumns[j] == 1)
                    {
                        specialCount++;
                        break;
                    }
                }
            }
        }
        return specialCount;
    }
}
