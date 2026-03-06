namespace LeetCode.CSharp.Problems.Easy;

public class Solution1784
{
    public bool CheckOnesSegment(string s)
    {
        return !s.Contains("01");
    }
}
