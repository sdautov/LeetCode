namespace LeetCode.CSharp.Problems.Medium;

public class Solution1689
{
    public int MinPartitions(string n)
    {
        for (int i = 9; i > 1; i--)
        {
            if (n.Contains((char)('0' + i)))
            {
                return i;
            }
        }
        return 1;
    }
}