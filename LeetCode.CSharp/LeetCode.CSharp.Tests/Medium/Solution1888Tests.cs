using LeetCode.CSharp.Problems.Medium;

namespace LeetCode.CSharp.Tests.Medium;

public class Solution1888Tests
{
    private readonly Solution1888 _sol = new();

    [Theory]
    [InlineData("111000", 2)]
    [InlineData("010", 0)]
    [InlineData("1110", 1)]
    public void MinFlipsExampleTestCases(string s, int expected)
    {
        Assert.Equal(expected, _sol.MinFlips(s));
    }

    [Theory]
    [InlineData("0", 0)]
    [InlineData("1", 0)]
    public void MinFlipsBorderValuesMinTests(string s, int expected)
    {
        Assert.Equal(expected, _sol.MinFlips(s));
    }

    [Theory]
    [InlineData("00", 1)]
    [InlineData("01", 0)]
    [InlineData("10", 0)]
    [InlineData("11", 1)]
    public void MinFlipsLength2FullTest(string s, int expected)
    {
        Assert.Equal(expected, _sol.MinFlips(s));
    }

    [Theory]
    [InlineData("000", 1)]
    [InlineData("001", 0)]
    [InlineData("010", 0)]
    [InlineData("011", 0)]
    [InlineData("100", 0)]
    [InlineData("101", 0)]
    [InlineData("110", 0)]
    [InlineData("111", 1)]
    public void MinFlipsLength3FullTest(string s, int expected)
    {
        Assert.Equal(expected, _sol.MinFlips(s));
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
    public void MinFlipsLength4FullTest(string s, int expected)
    {
        Assert.Equal(expected, _sol.MinFlips(s));
    }

    [Fact]
    public void MinFlipsBorderMaxAllZerosTest()
    {
        var s = new string('0', 100_000);

        var expected = 50_000;

        Assert.Equal(expected, _sol.MinFlips(s));
    }

    [Fact]
    public void MinFlipsBorderMaxAllOnesTest()
    {
        var s = new string('1', 100_000);

        var expected = 50_000;

        Assert.Equal(expected, _sol.MinFlips(s));
    }

    [Fact]
    public void MinFlipsBorderMaxHalfOnesHalfZerosTest()
    {
        var s = new string('1', 50_000) + new string('0', 50_000);

        var expected = 50_000;

        Assert.Equal(expected, _sol.MinFlips(s));
    }

    [Fact]
    public void MinFlipsOddHalfOnesOddHalfZerosTest()
    {
        var s = new string('1', 49_999) + new string('0', 49_999);

        var expected = 49_998;

        Assert.Equal(expected, _sol.MinFlips(s));
    }

    [Fact]
    public void MinFlipsOddHalfOnesEvenHalfZerosTest()
    {
        var s = new string('1', 49_999) + new string('0', 50_000);

        var expected = 49_998;

        Assert.Equal(expected, _sol.MinFlips(s));
    }

    [Fact]
    public void MinFlipsEvenHalfOnesOddHalfZerosTest()
    {
        var s = new string('1', 50_000) + new string('0', 49_999);

        var expected = 49_998;

        Assert.Equal(expected, _sol.MinFlips(s));
    }

    [Fact]
    public void MinFlipsBorderMaxAlternation01Test()
    {
        var charArray = new char[100_000];
        for (var i = 0; i < charArray.Length; i++)
        {
            charArray[i] = i % 2 == 0 ? '0' : '1';
        }
        var s = new string(charArray);

        var expected = 0;

        Assert.Equal(expected, _sol.MinFlips(s));
    }

    [Fact]
    public void MinFlipsBorderMaxAlternation10Test()
    {
        var charArray = new char[100_000];
        for (var i = 0; i < charArray.Length; i++)
        {
            charArray[i] = i % 2 == 0 ? '1' : '0';
        }
        var s = new string(charArray);

        var expected = 0;

        Assert.Equal(expected, _sol.MinFlips(s));
    }
}
