namespace LeetCode.CSharp.Problems.Easy;

public class Solution1758
{
    public int MinOperations(string s)
    {
        var diffBetwenStartsZeroString = 0;
        var diffBetwenStartsOneString = 0;
        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] != ((i % 2 == 0) ? '0' : '1'))
            {
                diffBetwenStartsZeroString++;
            }
            else
            {
                diffBetwenStartsOneString++;
            }
        }
        return Math.Min(
            diffBetwenStartsZeroString,
            diffBetwenStartsOneString);
    }
}
