using LeetCode.CSharp.Problems.Medium;

namespace LeetCode.CSharp.Tests.Medium;

public class Solution3129Tests
{
    private readonly Solution3129 _sol = new();

    [Theory]
    [InlineData(1, 1, 2, 2)]
    [InlineData(1, 2, 1, 1)]
    [InlineData(3, 3, 2, 14)]
    public void NumberOfStableArraysExampleTestCases(int zero, int one, int limit, int expected)
    {
        Assert.Equal(expected, _sol.NumberOfStableArrays(zero, one, limit));
    }

    [Theory]
    [InlineData(1, 1, 1, 2)]
    public void NumberOfStableArraysMinBorderValueTest(int zero, int one, int limit, int expected)
    {
        Assert.Equal(expected, _sol.NumberOfStableArrays(zero, one, limit));
    }

    [Theory]
    [InlineData(200, 1, 200, 201)]
    [InlineData(1, 200, 200, 201)]
    public void NumberOfStableArraysMaxBorderValueTest(int zero, int one, int limit, int expected)
    {
        Assert.Equal(expected, _sol.NumberOfStableArrays(zero, one, limit));
    }

    [Theory]
    [InlineData(1, 2, 1, 1)]
    [InlineData(2, 1, 1, 1)]
    [InlineData(2, 2, 1, 2)]
    [InlineData(1, 2, 2, 3)]
    [InlineData(2, 1, 2, 3)]
    [InlineData(2, 2, 2, 6)]
    public void NumberOfStableArraysAdditionalTests(int zero, int one, int limit, int expected)
    {
        Assert.Equal(expected, _sol.NumberOfStableArrays(zero, one, limit));
    }
}
