namespace LeetCode.CSharp.Problems.Medium;

public class Solution1980
{
    public string FindDifferentBinaryString(string[] nums)
    {
        var result = new char[nums.Length];
        for (var i = 0; i < nums.Length; i++)
        {
            result[i] = nums[i][i] == '0' ? '1' : '0';
        }
        return new string(result);
    }
}
