using Xunit;
using ValidareSudoku;

namespace ValidareSudoku.Tests
{
    public class SudokuValid
    {
        [Fact]
        public void Test1()
        {
            int[] linie1 = { 8, 5, 9, 6, 1, 2, 4, 3, 7 };
            int[] linie2 = { 7, 2, 3, 8, 5, 4, 1, 6, 9 };
            int[] linie3 = { 1, 6, 4, 3, 7, 9, 5, 2, 8 };
            int[] linie4 = { 9, 8, 6, 1, 4, 7, 3, 5, 2 };
            int[] linie5 = { 3, 7, 5, 2, 6, 8, 9, 1, 4 };
            int[] linie6 = { 2, 4, 1, 5, 9, 3, 7, 8, 6 };
            int[] linie7 = { 4, 3, 2, 9, 8, 1, 6, 7, 5 };
            int[] linie8 = { 6, 1, 7, 4, 2, 5, 8, 9, 3 };
            int[] linie9 = { 5, 9, 8, 7, 3, 6, 2, 4, 1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.True(ValidareSudoku.EsteValid(tabelaSudoku));
        }

        [Fact]
        public void Test2()
        {
            int[] linie1 = { 8, 5, 1, 6, 1, 2, 4, 3, 7 };
            int[] linie2 = { 7, 2, 3, 8, 5, 4, 1, 6, 9 };
            int[] linie3 = { 1, 6, 4, 3, 7, 9, 5, 2, 8 };
            int[] linie4 = { 9, 8, 6, 1, 4, 7, 3, 5, 2 };
            int[] linie5 = { 3, 7, 5, 2, 6, 8, 9, 1, 4 };
            int[] linie6 = { 2, 4, 1, 5, 9, 3, 7, 8, 6 };
            int[] linie7 = { 4, 3, 2, 9, 8, 1, 6, 7, 5 };
            int[] linie8 = { 6, 1, 7, 4, 2, 5, 8, 9, 3 };
            int[] linie9 = { 5, 9, 8, 7, 3, 6, 2, 4, 1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.EsteValid(tabelaSudoku));
        }

        [Fact]
        public void Test3()
        {
            int[] linie1 = { 8, 5, 9, 6, 1, 2, 4, 3, 7 };
            int[] linie2 = { 7, 2, 3, 8, 5, 4, 1, 6, 9 };
            int[] linie3 = { 1, 6, 4, 3, 7, 9, 5, 2, 8 };
            int[] linie4 = { 9, 8, 6, 1, 4, 7, 3, 5, 2 };
            int[] linie5 = { 3, 7, 5, 2, 6, 8, 9, 1, 4 };
            int[] linie6 = { 2, 4, 1, 5, 9, 3, 7, 8, 2 };
            int[] linie7 = { 4, 3, 2, 9, 8, 1, 6, 7, 5 };
            int[] linie8 = { 6, 1, 7, 4, 2, 5, 8, 9, 3 };
            int[] linie9 = { 5, 9, 8, 7, 3, 6, 2, 4, 1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.EsteValid(tabelaSudoku));
        }

        [Fact]
        public void Test4()
        {
            int[] linie1 = { 8, 5, 9, 6, 1, 2, 4, 3, 7 };
            int[] linie2 = { 7, 2, 3, 8, 5, 4, 1, 6, 9 };
            int[] linie3 = { 1, 6, 4, 3, 7, 9, 5, 2, 8 };
            int[] linie4 = { 9, 8, 6, 1, 4, 7, 3, 5, 2 };
            int[] linie5 = { 3, 7, 5, 2, 6, 8, 9, 1, 4 };
            int[] linie6 = { 2, 4, 1, 5, 9, 3, 7, 8, 6 };
            int[] linie7 = { 4, 3, 2, 9, 8, 1, 1, 7, 5 };
            int[] linie8 = { 6, 1, 7, 4, 2, 5, 8, 9, 3 };
            int[] linie9 = { 5, 9, 8, 7, 3, 6, 2, 4, 1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.EsteValid(tabelaSudoku));
        }

        [Fact]
        public void Test5()
        {
            int[] linie1 = { 8, 5, 9, 6, 1, 2, 4, 3, 7 };
            int[] linie2 = { 7, 2, 3, 8, 5, 4, 1, 6, 9 };
            int[] linie3 = { 1, 6, 4, 3, 7, 9, 5, 2, 8 };
            int[] linie4 = { 9, 8, 6, 1, 4, 7, 3, 5, 2 };
            int[] linie5 = { 3, 7, 5, 2, 6, 8, 9, 1, 4 };
            int[] linie6 = { 2, 4, 1, 5, 9, 3, 7, 8, 6 };
            int[] linie7 = { 4, 3, 2, 9, 8, 1, 6, 7, 5 };
            int[] linie8 = { 6, 1, 7, 4, 2, 5, 8, 9, 3 };
            int[] linie9 = { 5, 9, 1, 7, 3, 6, 2, 4, 1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.EsteValid(tabelaSudoku));
        }

        [Fact]
        public void Test6()
        {
            int[] linie1 = { 8, 5, 9, -6, -1, -2, -4, -3, -7 };
            int[] linie2 = { 7, 2, 3, -8, -5, -4, -1, -6, -9 };
            int[] linie3 = { 2, 6, 4, -3, -7, -9, -5, -2, -8 };
            int[] linie4 = { -9, -8, -6, -1, -4, -7, -3, -5, -2 };
            int[] linie5 = { -3, -7, -5, -2, -6, -8, -9, -1, -4 };
            int[] linie6 = { -2, -4, -1, -5, -9, -3, -7, -8, -6 };
            int[] linie7 = { -4, -3, -2, -9, -8, -1, -6, -7, -5 };
            int[] linie8 = { -6, -1, -7, -4, -2, -5, -8, -9, -3 };
            int[] linie9 = { -5, -9, -8, -7, -3, -6, -2, -4, -1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.EsteValid(tabelaSudoku));
        }

        [Fact]
        public void Test7()
        {
            int[] linie1 = { -8, -5, -9, 6, 1, 2, -4, -3, -7 };
            int[] linie2 = { -7, -2, -3, 8, 5, 1, -1, -6, -9 };
            int[] linie3 = { -1, -6, -4, 3, 7, 9, -5, -2, -8 };
            int[] linie4 = { -9, -8, -6, -1, -4, -7, -3, -5, -2 };
            int[] linie5 = { -3, -7, -5, -2, -6, -8, -9, -1, -4 };
            int[] linie6 = { -2, -4, -1, -5, -9, -3, -7, -8, -6 };
            int[] linie7 = { -4, -3, -2, -9, -8, -1, -6, -7, -5 };
            int[] linie8 = { -6, -1, -7, -4, -2, -5, -8, -9, -3 };
            int[] linie9 = { -5, -9, -8, -7, -3, -6, -2, -4, -1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.EsteValid(tabelaSudoku));
        }

        [Fact]
        public void Test8()
        {
            int[] linie1 = { -8, -5, -9, -6, -1, -2, 4, 3, 7 };
            int[] linie2 = { -7, -2, -3, -8, -5, -4, 1, 6, 9 };
            int[] linie3 = { -1, -6, -4, -3, -7, -9, 3, 2, 8 };
            int[] linie4 = { -9, -8, -6, -1, -4, -7, -3, -5, -2 };
            int[] linie5 = { -3, -7, -5, -2, -6, -8, -9, -1, -4 };
            int[] linie6 = { -2, -4, -1, -5, -9, -3, -7, -8, -6 };
            int[] linie7 = { -4, -3, -2, -9, -8, -1, -6, -7, -5 };
            int[] linie8 = { -6, -1, -7, -4, -2, -5, -8, -9, -3 };
            int[] linie9 = { -5, -9, -8, -7, -3, -6, -2, -4, -1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.EsteValid(tabelaSudoku));
        }
        [Fact]
        public void Test9()
        {
            int[] linie1 = { -8, -5, -9, -6, -1, -2, -4, -3, -7 };
            int[] linie2 = { -7, -2, -3, -8, -5, -4, -1, -6, -9 };
            int[] linie3 = { -1, -6, -4, -3, -7, -9, -5, -2, -8 };
            int[] linie4 = { 9, 8, 6, -1, -4, -7, -3, -5, -2 };
            int[] linie5 = { 3, 7, 9, -2, -6, -8, -9, -1, -4 };
            int[] linie6 = { 2, 4, 1, -5, -9, -3, -7, -8, -6 };
            int[] linie7 = { -4, -3, -2, -9, -8, -1, -6, -7, -5 };
            int[] linie8 = { -6, -1, -7, -4, -2, -5, -8, -9, -3 };
            int[] linie9 = { -5, -9, -8, -7, -3, -6, -2, -4, -1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.EsteValid(tabelaSudoku));
        }
        [Fact]
        public void Test10()
        {
            int[] linie1 = { -8, -5, -9, -6, -1, -2, -4, -3, -7 };
            int[] linie2 = { -7, -2, -3, -8, -5, -4, -1, -6, -9 };
            int[] linie3 = { -1, -6, -4, -3, -7, -9, -5, -2, -8 };
            int[] linie4 = { -9, -8, -6, 1, 4, 7, -3, -5, -2 };
            int[] linie5 = { -3, -7, -5, 2, 6, 8, -9, -1, -4 };
            int[] linie6 = { -2, -4, -1, 7, 9, 3, -7, -8, -6 };
            int[] linie7 = { -4, -3, -2, -9, -8, -1, -6, -7, -5 };
            int[] linie8 = { -6, -1, -7, -4, -2, -5, -8, -9, -3 };
            int[] linie9 = { -5, -9, -8, -7, -3, -6, -2, -4, -1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.EsteValid(tabelaSudoku));
        }
        [Fact]
        public void Test11()
        {
            int[] linie1 = { -8, -5, -9, -6, -1, -2, -4, -3, -7 };
            int[] linie2 = { -7, -2, -3, -8, -5, -4, -1, -6, -9 };
            int[] linie3 = { -1, -6, -4, -3, -7, -9, -5, -2, -8 };
            int[] linie4 = { -9, -8, -6, -1, -4, -7, 3, 5, 2 };
            int[] linie5 = { -3, -7, -5, -2, -6, -8, 9, 1, 4 };
            int[] linie6 = { -2, -4, -1, -5, -9, -3, 7, 3, 6 };
            int[] linie7 = { -4, -3, -2, -9, -8, -1, -6, -7, -5 };
            int[] linie8 = { -6, -1, -7, -4, -2, -5, -8, -9, -3 };
            int[] linie9 = { -5, -9, -8, -7, -3, -6, -2, -4, -1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.EsteValid(tabelaSudoku));
        }
        [Fact]
        public void Test12()
        {
            int[] linie1 = { -8, -5, -9, -6, -1, -2, -4, -3, -7 };
            int[] linie2 = { -7, -2, -3, -8, -5, -4, -1, -6, -9 };
            int[] linie3 = { -1, -6, -4, -3, -7, -9, -5, -2, -8 };
            int[] linie4 = { -9, -8, -6, -1, -4, -7, -3, -5, -2 };
            int[] linie5 = { -3, -7, -5, -2, -6, -8, -9, -1, -4 };
            int[] linie6 = { -2, -4, -1, -5, -9, -3, -7, -8, -6 };
            int[] linie7 = { 4, 3, 2, -9, -8, -1, -6, -7, -5 };
            int[] linie8 = { 6, 1, 7, -4, -2, -5, -8, -9, -3 };
            int[] linie9 = { 7, 9, 8, -7, -3, -6, -2, -4, -1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.EsteValid(tabelaSudoku));
        }
        [Fact]
        public void Test13()
        {
            int[] linie1 = { -8, -5, -9, -6, -1, -2, -4, -3, -7 };
            int[] linie2 = { -7, -2, -3, -8, -5, -4, -1, -6, -9 };
            int[] linie3 = { -1, -6, -4, -3, -7, -9, -5, -2, -8 };
            int[] linie4 = { -9, -8, -6, -1, -4, -7, -3, -5, -2 };
            int[] linie5 = { -3, -7, -5, -2, -6, -8, -9, -1, -4 };
            int[] linie6 = { -2, -4, -1, -5, -9, -3, -7, -8, -6 };
            int[] linie7 = { -4, -3, -2, 9, 8, 1, -6, -7, -5 };
            int[] linie8 = { -6, -1, -7, 4, 2, 5, -8, -9, -3 };
            int[] linie9 = { -5, -9, -8, 7, 3, 8, -2, -4, -1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.EsteValid(tabelaSudoku));
        }
        [Fact]
        public void Test14()
        {
            int[] linie1 = { -8, -5, -9, -6, -1, -2, -4, -3, -7 };
            int[] linie2 = { -7, -2, -3, -8, -5, -4, -1, -6, -9 };
            int[] linie3 = { -1, -6, -4, -3, -7, -9, -5, -2, -8 };
            int[] linie4 = { -9, -8, -6, -1, -4, -7, -3, -5, -2 };
            int[] linie5 = { -3, -7, -5, -2, -6, -8, -9, -1, -4 };
            int[] linie6 = { -2, -4, -1, -5, -9, -3, -7, -8, -6 };
            int[] linie7 = { -4, -3, -2, -9, -8, -1, 1, 7, 5 };
            int[] linie8 = { -6, -1, -7, -4, -2, -5, 8, 9, 3 };
            int[] linie9 = { -5, -9, -8, -7, -3, -6, 2, 4, 1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.EsteValid(tabelaSudoku));
        }
        [Fact]
        public void Test15()
        {
            int[] linie1 = { -8, -5, -9, -6, 1, -2, -4, -3, -7 };
            int[] linie2 = { -7, -2, -3, -8, 5, -4, -1, -6, -9 };
            int[] linie3 = { -1, -6, -4, -3, 2, -9, -5, -2, -8 };
            int[] linie4 = { -9, -8, -6, -1, 4, -7, -3, -5, -2 };
            int[] linie5 = { -3, -7, -5, -2, 6, -8, -9, -1, -4 };
            int[] linie6 = { -2, -4, -1, -5, 9, -3, -7, -8, -6 };
            int[] linie7 = { -4, -3, -2, -9, 8, -1, -6, -7, -5 };
            int[] linie8 = { -6, -1, -7, -4, 2, -5, -8, -9, -3 };
            int[] linie9 = { -5, -9, -8, -7, 3, -6, -2, -4, -1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.EsteValid(tabelaSudoku));
        }
        [Fact]
        public void Test16()
        {
            int[] linie1 = { -8, -5, -9, -6, -1, -2, -4, -3, -7 };
            int[] linie2 = { -7, -2, -3, -8, -5, -4, -1, -6, -9 };
            int[] linie3 = { -1, -6, -4, -3, -7, -9, -5, -2, -8 };
            int[] linie4 = { -9, -8, -6, -1, -4, -7, -3, -5, -2 };
            int[] linie5 = { -3, -7, -5, -2, -6, -8, -9, -1, -4 };
            int[] linie6 = { -2, -4, -1, -5, -9, -3, -7, -8, -6 };
            int[] linie7 = { -4, -3, -2, -9, -8, -1, -6, -7, -5 };
            int[] linie8 = { -6, -1, -7, -4, -2, -5, -8, -9, -3 };
            int[] linie9 = { 5, 9, 3, 7, 3, 6, 2, 4, 1 };

            int[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.EsteValid(tabelaSudoku));
        }
    }
}