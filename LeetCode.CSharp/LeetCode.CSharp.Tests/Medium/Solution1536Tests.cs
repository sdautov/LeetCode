using LeetCode.CSharp.Problems.Medium;

namespace LeetCode.CSharp.Tests.Medium;

public class Solution1536Tests
{
    private readonly Solution1536 _sol = new();

    [Fact]
    public void MinSwapsExampleTestCase1()
    {
        int[][] grid = [
            [0,0,1],
            [1,1,0],
            [1,0,0]
        ];

        var expected = 3;

        Assert.Equal(expected, _sol.MinSwaps(grid));
    }

    [Fact]
    public void MinSwapsExampleTestCase2()
    {
        int[][] grid = [
            [0,1,1,0],
            [0,1,1,0],
            [0,1,1,0],
            [0,1,1,0]
        ];

        var expected = -1;

        Assert.Equal(expected, _sol.MinSwaps(grid));
    }

    [Fact]
    public void MinSwapsExampleTestCase3()
    {
        int[][] grid = [
            [1,0,0],
            [1,1,0],
            [1,1,1]
        ];

        var expected = 0;

        Assert.Equal(expected, _sol.MinSwaps(grid));
    }

    [Fact]
    public void MinSwapsBorderValuesMinTest0()
    {
        int[][] grid = [
            [0]
        ];

        var expected = 0;

        Assert.Equal(expected, _sol.MinSwaps(grid));
    }

    [Fact]
    public void MinSwapsBorderValuesMinTest1()
    {
        int[][] grid = [
            [1]
        ];

        var expected = 0;

        Assert.Equal(expected, _sol.MinSwaps(grid));
    }

    [Fact]
    public void MinSwapsBorderCorrectCase1()
    {
        int[][] grid = [
            [1,0,0,0],
            [1,1,0,0],
            [1,1,1,0],
            [1,1,1,1]
        ];

        var expected = 0;

        Assert.Equal(expected, _sol.MinSwaps(grid));
    }

    [Fact]
    public void MinSwapsBorderCorrectCase2()
    {
        int[][] grid = [
            [1,0,0,0],
            [0,1,0,0],
            [0,0,1,0],
            [0,0,0,1]
        ];

        var expected = 0;

        Assert.Equal(expected, _sol.MinSwaps(grid));
    }

    [Fact]
    public void MinSwapsBorderUncorrectCase1()
    {
        int[][] grid = [
            [1,1,0,0],
            [1,1,0,0],
            [1,1,1,0],
            [1,1,1,1]
        ];

        var expected = -1;

        Assert.Equal(expected, _sol.MinSwaps(grid));
    }

    [Fact]
    public void MinSwapsBorderUncorrectCase2()
    {
        int[][] grid = [
            [0,1,0,0],
            [0,1,0,0],
            [0,0,1,0],
            [0,0,0,1]
        ];

        var expected = -1;

        Assert.Equal(expected, _sol.MinSwaps(grid));
    }

    [Fact]
    public void MinSwapsWorstSwapsCountTest()
    {
        int[][] grid = [
            [0,0,0,0,1],
            [1,1,1,1,0],
            [1,1,1,0,0],
            [1,1,0,0,0],
            [1,0,0,0,0]
        ];

        var expected = 10;

        Assert.Equal(expected, _sol.MinSwaps(grid));
    }
}
