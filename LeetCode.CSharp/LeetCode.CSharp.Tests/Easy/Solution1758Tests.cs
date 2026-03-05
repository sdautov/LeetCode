using LeetCode.CSharp.Problems.Easy;

namespace LeetCode.CSharp.Tests.Easy;

public class Solution1758Tests
{
    private readonly Solution1758 _sol = new();

    [Theory]
    [InlineData("0100", 1)]
    [InlineData("10", 0)]
    [InlineData("1111", 2)]
    public void MinOperationsExampleTestCases(string s, int expected)
    {
        Assert.Equal(expected, _sol.MinOperations(s));
    }

    [Theory]
    [InlineData("000", 1)]
    [InlineData("001", 1)]
    [InlineData("010", 0)]
    [InlineData("011", 1)]
    [InlineData("100", 1)]
    [InlineData("101", 0)]
    [InlineData("110", 1)]
    [InlineData("111", 1)]
    public void MinOperationsLength3FullTests(string s, int expected)
    {
        Assert.Equal(expected, _sol.MinOperations(s));
    }

    [Theory]
    [InlineData("0000", 2)]
    [InlineData("0001", 1)]
    [InlineData("0010", 1)]
    [InlineData("0011", 2)]
    [InlineData("0100", 1)]
    [InlineData("0101", 0)]
    [InlineData("0110", 2)]
    [InlineData("0111", 1)]
    [InlineData("1000", 1)]
    [InlineData("1001", 2)]
    [InlineData("1010", 0)]
    [InlineData("1011", 1)]
    [InlineData("1100", 2)]
    [InlineData("1101", 1)]
    [InlineData("1110", 1)]
    [InlineData("1111", 2)]
    public void MinOperationsLength4FullTests(string s, int expected)
    {
        Assert.Equal(expected, _sol.MinOperations(s));
    }

    [Theory]
    [InlineData("0", 0)]
    [InlineData("1", 0)]
    public void MinOperationsBorderMinTests(string s, int expected)
    {
        Assert.Equal(expected, _sol.MinOperations(s));
    }

    [Fact]
    public void MinOperationsBorderMaxTest0()
    {
        var s = new string('0', 10_000);

        var expected = 5000;

        Assert.Equal(expected, _sol.MinOperations(s));
    }

    [Fact]
    public void MinOperationsBorderMaxTest1()
    {
        var s = new string('1', 10_000);

        var expected = 5000;

        Assert.Equal(expected, _sol.MinOperations(s));
    }

    [Fact]
    public void MinOperationsBorderMaxTest01()
    {
        var charArray = new char[10_000];
        for (int i = 0; i < charArray.Length; i++)
        {
            charArray[i] = i % 2 == 0 ? '0' : '1';
        }
        var s = new string(charArray);

        var expected = 0;

        Assert.Equal(expected, _sol.MinOperations(s));
    }

    [Fact]
    public void MinOperationsBorderMaxTest10()
    {
        var charArray = new char[10_000];
        for (int i = 0; i < charArray.Length; i++)
        {
            charArray[i] = i % 2 == 0 ? '1' : '0';
        }
        var s = new string(charArray);

        var expected = 0;

        Assert.Equal(expected, _sol.MinOperations(s));
    }
}
