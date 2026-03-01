using LeetCode.CSharp.Problems.Easy;

namespace LeetCode.CSharp.Tests.Easy;

public class Solution1Tests
{
    private readonly Solution1 _sol = new();

    [Theory]
    [InlineData(new int[] { 2, 7, 11, 15 }, 9, new int[] { 0, 1 })]
    [InlineData(new int[] { 3, 2, 4 }, 6, new int[] { 1, 2 })]
    [InlineData(new int[] { 3, 3 }, 6, new int[] { 0, 1 })]
    public void TwoSumExampleTests(int[] nums, int target, int[] expected)
    {
        Assert.Equal(expected, _sol.TwoSum(nums, target));
    }
}
