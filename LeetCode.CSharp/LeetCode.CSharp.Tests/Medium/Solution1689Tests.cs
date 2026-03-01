using LeetCode.CSharp.Problems.Medium;

namespace LeetCode.CSharp.Tests.Medium;

public class Solution1689Tests
{
    private readonly Solution1689 _sol = new();

    [Theory]
    [InlineData("32", 3)]
    [InlineData("82734", 8)]
    [InlineData("27346209830709182346", 9)]
    public void MinPartitionsExampleTests(string n, int expected)
    {
        Assert.Equal(expected, _sol.MinPartitions(n));
    }

    [Fact]
    public void MinPartitionsBorderValuesMinTest()
    {
        var n = "1";

        var expected = 1;

        Assert.Equal(expected, _sol.MinPartitions(n));
    }

    [Fact]
    public void MinPartitionsBorderValuesMaxTest()
    {
        var n = new string('9', 100_000);

        var expected = 9;

        Assert.Equal(expected, _sol.MinPartitions(n));
    }
}
