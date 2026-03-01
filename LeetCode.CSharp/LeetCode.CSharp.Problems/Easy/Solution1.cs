namespace LeetCode.CSharp.Problems.Easy;

public class Solution1
{
    public int[] TwoSum(int[] nums, int target)
    {
        var numToIndex = new Dictionary<int, int>();
        for (int i = 0; i < nums.Length; i++)
        {
            var delta = target - nums[i];
            if (numToIndex.TryGetValue(delta, out var index))
            {
                return [index, i];
            }
            else
            {
                _ = numToIndex.TryAdd(nums[i], i);
            }
        }
        throw new ArgumentException("Solution not found");
    }
}
