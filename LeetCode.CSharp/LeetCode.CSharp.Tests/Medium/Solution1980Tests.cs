using LeetCode.CSharp.Problems.Medium;

namespace LeetCode.CSharp.Tests.Medium;

public class Solution1980Tests
{
    private readonly Solution1980 _sol = new();

    public static TheoryData<string[]> StringBatch1 => GetStringBatch(1);

    public static TheoryData<string[]> StringBatch2 => GetStringBatch(2);

    public static TheoryData<string[]> StringBatch3 => GetStringBatch(3);

    public static TheoryData<string[]> StringBatch4 => GetStringBatch(4);

    private static TheoryData<string[]> GetStringBatch(int length)
    {
        var data = new TheoryData<string[]>();
        var combinations = (int)Math.Pow(2, length);
        for (var i = 0; i <= combinations - length; i += length)
        {
            var batch = Enumerable.Range(i, length)
                .Select(x => Convert.ToString(x, 2).PadLeft(length, '0'))
                .ToArray();
            data.Add(batch);
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(StringBatch1))]
    [MemberData(nameof(StringBatch2))]
    [MemberData(nameof(StringBatch3))]
    [MemberData(nameof(StringBatch4))]
    public void FindDifferentBinaryStringTests(string[] nums)
    {
        var result = _sol.FindDifferentBinaryString(nums);

        Assert.Equal(nums.Length, result.Length);
        Assert.False(nums.Contains(result));
    }
}
