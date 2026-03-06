using LeetCode.CSharp.Problems.Easy;

namespace LeetCode.CSharp.Tests.Easy;

public class Solution1784Tests
{
    private readonly Solution1784 _sol = new();

    [Theory]
    [InlineData("1001", false)]
    [InlineData("110", true)]
    public void CheckOnesSegmentExampleTestCases(string s, bool expected)
    {
        Assert.Equal(expected, _sol.CheckOnesSegment(s));
    }

    [Theory]
    [InlineData("10", true)]
    [InlineData("11", true)]
    public void CheckOnesSegmentLength2FullTest(string s, bool expected)
    {
        Assert.Equal(expected, _sol.CheckOnesSegment(s));
    }

    [Theory]
    [InlineData("100", true)]
    [InlineData("101", false)]
    [InlineData("110", true)]
    [InlineData("111", true)]
    public void CheckOnesSegmentLength3FullTest(string s, bool expected)
    {
        Assert.Equal(expected, _sol.CheckOnesSegment(s));
    }

    [Theory]
    [InlineData("1000", true)]
    [InlineData("1001", false)]
    [InlineData("1010", false)]
    [InlineData("1011", false)]
    [InlineData("1100", true)]
    [InlineData("1101", false)]
    [InlineData("1110", true)]
    [InlineData("1111", true)]
    public void CheckOnesSegmentLength4FullTest(string s, bool expected)
    {
        Assert.Equal(expected, _sol.CheckOnesSegment(s));
    }

    [Theory]
    [InlineData("1", true)]
    public void CheckOnesSegmentBorderMinTest(string s, bool expected)
    {
        Assert.Equal(expected, _sol.CheckOnesSegment(s));
    }

    [Fact]
    public void CheckOnesSegmentBorderMaxAllOnesTest()
    {
        var s = new string('1', 100);

        Assert.True(_sol.CheckOnesSegment(s));
    }

    [Fact]
    public void CheckOnesSegmentBorderMaxSingleOneFollowedByZerosTest()
    {
        var s = "1".PadRight(100, '0');

        Assert.True(_sol.CheckOnesSegment(s));
    }

    [Fact]
    public void CheckOnesSegmentBorderMaxHalfOnesHalfZerosTest()
    {
        var s = new string('1', 50) + new string('0', 50);

        Assert.True(_sol.CheckOnesSegment(s));
    }

    [Fact]
    public void CheckOnesSegmentBorderMaxAlternationTest()
    {
        var charArray = new char[100];
        for (var i = 0; i < charArray.Length; i++)
        {
            charArray[i] = i % 2 == 0 ? '1' : '0';
        }
        var s = new string(charArray);

        Assert.False(_sol.CheckOnesSegment(s));
    }
}
