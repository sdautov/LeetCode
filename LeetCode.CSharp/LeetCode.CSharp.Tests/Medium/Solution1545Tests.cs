using LeetCode.CSharp.Problems.Medium;

namespace LeetCode.CSharp.Tests.Medium;

public class Solution1545Tests
{
    private readonly Solution1545 _sol = new();

    [Theory]
    [InlineData(3, 1, '0')]
    [InlineData(4, 11, '1')]
    public void FindKthBitExampleTestCases(int n, int k, char expected)
    {
        Assert.Equal(expected, _sol.FindKthBit(n, k));
    }

    [Theory]
    [InlineData(1, 1, '0')]
    [InlineData(20, 1, '0')]
    [InlineData(20, 524288, '1')]
    [InlineData(20, 1048575, '1')]
    public void FindKthBitBorderValuesTests(int n, int k, char expected)
    {
        Assert.Equal(expected, _sol.FindKthBit(n, k));
    }

    [Theory]
    [InlineData(4, 1, '0')]
    [InlineData(4, 2, '1')]
    [InlineData(4, 3, '1')]
    [InlineData(4, 4, '1')]
    [InlineData(4, 5, '0')]
    [InlineData(4, 6, '0')]
    [InlineData(4, 7, '1')]
    [InlineData(4, 8, '1')]
    [InlineData(4, 9, '0')]
    [InlineData(4, 10, '1')]
    [InlineData(4, 11, '1')]
    [InlineData(4, 12, '0')]
    [InlineData(4, 13, '0')]
    [InlineData(4, 14, '0')]
    [InlineData(4, 15, '1')]
    public void FindKthBitAdditionalTests(int n, int k, char expected)
    {
        Assert.Equal(expected, _sol.FindKthBit(n, k));
    }
}
