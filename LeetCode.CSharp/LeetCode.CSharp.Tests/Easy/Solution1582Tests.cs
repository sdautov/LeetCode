using LeetCode.CSharp.Problems.Easy;

namespace LeetCode.CSharp.Tests.Easy
{
    public class Solution1582Tests
    {
        private readonly Solution1582 _sol = new();

        [Fact]
        public void NumSpecialExampleTestCase1()
        {
            int[][] mat = [
                [1, 0, 0],
                [0, 0, 1],
                [1, 0, 0]
            ];

            var expected = 1;

            Assert.Equal(expected, _sol.NumSpecial(mat));
        }

        [Fact]
        public void NumSpecialExampleTestCase2()
        {
            int[][] mat = [
                [1, 0, 0],
                [0, 1, 0],
                [0, 0, 1]
            ];

            var expected = 3;

            Assert.Equal(expected, _sol.NumSpecial(mat));
        }

        [Fact]
        public void NumSpecialCorner1Test()
        {
            int[][] mat = [
                [1, 1, 0],
                [0, 1, 0],
                [0, 0, 1]
            ];

            var expected = 1;

            Assert.Equal(expected, _sol.NumSpecial(mat));
        }

        [Fact]
        public void NumSpecialCorner2Test()
        {
            int[][] mat = [
                [0, 1, 0],
                [1, 1, 0],
                [0, 0, 1]
            ];

            var expected = 1;

            Assert.Equal(expected, _sol.NumSpecial(mat));
        }

        [Fact]
        public void NumSpecialCorner3Test()
        {
            int[][] mat = [
                [0, 1, 0],
                [1, 1, 0],
                [0, 0, 0]
            ];

            var expected = 0;

            Assert.Equal(expected, _sol.NumSpecial(mat));
        }

        [Fact]
        public void NumSpecialCorner4Test()
        {
            int[][] mat = [
                [0, 0, 1],
                [1, 0, 1],
                [0, 0, 0]
            ];

            var expected = 0;

            Assert.Equal(expected, _sol.NumSpecial(mat));
        }

        [Fact]
        public void NumSpecialMainAndSideDiagonalTest()
        {
            int[][] mat = [
                [1, 0, 1],
                [0, 1, 0],
                [1, 0, 1]
            ];

            var expected = 1;

            Assert.Equal(expected, _sol.NumSpecial(mat));
        }

        [Fact]
        public void NumSpecialTriangleTest()
        {
            int[][] mat = [
                [1, 0, 1],
                [0, 1, 0],
                [0, 0, 0]
            ];

            var expected = 1;

            Assert.Equal(expected, _sol.NumSpecial(mat));
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(1, 1)]
        public void NumSpecialBorderMinTests(int value, int expected)
        {
            int[][] mat = [[value]];
            Assert.Equal(expected, _sol.NumSpecial(mat));
        }

        [Fact]
        public void NumSpecialBorderMaxTest0()
        {
            var mat = new int[100][];
            for (var i = 0; i < mat.Length; i++)
            {
                mat[i] = new int[100];
                for (var j = 0; j < mat[i].Length; j++)
                {
                    mat[i][j] = 0;
                }
            }

            var expected = 0;

            Assert.Equal(expected, _sol.NumSpecial(mat));
        }

        [Fact]
        public void NumSpecialBorderMaxTest1()
        {
            var mat = new int[100][];
            for (var i = 0; i < mat.Length; i++)
            {
                mat[i] = new int[100];
                for (var j = 0; j < mat[i].Length; j++)
                {
                    mat[i][j] = 1;
                }
            }

            var expected = 0;

            Assert.Equal(expected, _sol.NumSpecial(mat));
        }

        [Fact]
        public void NumSpecialBorderMaxTestMainDiagonal()
        {
            var mat = new int[100][];
            for (var i = 0; i < mat.Length; i++)
            {
                mat[i] = new int[100];
                for (var j = 0; j < mat[i].Length; j++)
                {
                    mat[i][j] = i == j ? 1 : 0;
                }
            }

            var expected = 100;

            Assert.Equal(expected, _sol.NumSpecial(mat));
        }

        [Fact]
        public void NumSpecialBorderMaxTestSideDiagonal()
        {
            var mat = new int[100][];
            for (var i = 0; i < mat.Length; i++)
            {
                mat[i] = new int[100];
                for (var j = 0; j < mat[i].Length; j++)
                {
                    mat[i][j] = i == (mat[i].Length - 1 - j) ? 1 : 0;
                }
            }

            var expected = 100;

            Assert.Equal(expected, _sol.NumSpecial(mat));
        }

        [Fact]
        public void NumSpecialBorderMaxTestMainAndSideDiagonal()
        {
            var mat = new int[100][];
            for (var i = 0; i < mat.Length; i++)
            {
                mat[i] = new int[100];
                for (var j = 0; j < mat[i].Length; j++)
                {
                    if (i == j || i == (mat[i].Length - 1 - j))
                    {
                        mat[i][j] = 1;
                    }
                    else
                    {
                        mat[i][j] = 0;
                    }
                }
            }

            var expected = 0;

            Assert.Equal(expected, _sol.NumSpecial(mat));
        }

        [Fact]
        public void NumSpecialNonSquareMatrixTest1()
        {
            var mat = new int[5][];
            for (var i = 0; i < mat.Length; i++)
            {
                mat[i] = new int[10];
                for (var j = 0; j < mat[i].Length; j++)
                {
                    mat[i][j] = i == j ? 1 : 0;
                }
            }

            var expected = 5;

            Assert.Equal(expected, _sol.NumSpecial(mat));
        }

        [Fact]
        public void NumSpecialNonSquareMatrixTest2()
        {
            var mat = new int[10][];
            for (var i = 0; i < mat.Length; i++)
            {
                mat[i] = new int[5];
                for (var j = 0; j < mat[i].Length; j++)
                {
                    mat[i][j] = i == j ? 1 : 0;
                }
            }

            var expected = 5;

            Assert.Equal(expected, _sol.NumSpecial(mat));
        }
    }
}
