using Xunit;
using ValidareSudoku;

namespace ValidareSudoku.Tests
{
    public class SudokuFormat
    {
        [Fact]
        public void Test1()
        {
            string[] linie1 = { "8", "5", "9", "6", "1", "2", "4", "3", "7" };
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "1" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.True(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }

        [Fact]
        public void Test2()
        {
            string[] linie1 = { "8", "5", "9", "6", "1", "2", "4", "3", "7" };
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "a", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "1" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }

        [Fact]
        public void Test3()
        {
            string[] linie1 = { "&", "5", "9", "6", "1", "2", "4", "3", "7" };
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "1" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }

        [Fact]
        public void Test4()
        {
            string[] linie1 = { "8", "5", "9", "6", "1", "2", "4", "3", "7" };
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "l" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }

        [Fact]
        public void Test5()
        {
            string[] linie1 = { "8", "5", "9", "6", "1", "2", "4", "3", "7" };
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "10", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "1" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }

        [Fact]
        public void Test6()
        {
            string[] linie1 = { "8", "5", "9", "6", "1", "2", "4", "3", "7", "7" };
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6", "9", "6" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8", "2" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2", "3" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4", "8" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6", "1" };
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7", "5", "4" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3", "5" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "1", "9" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }

        [Fact]
        public void Test7()
        {
            string[] linie1 = { "8", "5", "9", "6", "1", "2", "4", "3", "7" };
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "1" };
            string[] linie10 = { "5", "9", "8", "7", "3", "6", "2", "4", "1" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9, linie10 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }

        [Fact]
        public void Test8()
        {
            string[] linie1 = { "8", "5", "9", "6", "1", "2", "4", "3", "7" };
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }
        [Fact]
        public void Test9()
        {
            string[] linie1 = { "8", "5", "9", "6", "1", "2", "4", "3"};
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6"};
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2"};
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5"};
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1"};
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8"};
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7"};
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9"};
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4"};

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }
        [Fact]
        public void Test10()
        {
            string[] linie1 = { "8", "5", "9", "6", "0", "2", "4", "3", "7" };
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "1" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }
        [Fact]
        public void Test11()
        {
            string[] linie1 = { "8", "5", "9", "6", "10", "2", "4", "3", "7" };
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "1" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }
        [Fact]
        public void Test12()
        {
            string[] linie1 = { "-8", "5", "9", "6", "1", "2", "4", "3", "7" };
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "1" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }
        [Fact]
        public void Test13()
        {
            string[] linie1 = { "8", "5", "9", "6", "1", "2", "4", "3", "7" };
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "-10" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }
        [Fact]
        public void Test14()
        {
            string[] linie1 = { "8", "5", "9", "6", "1", "2", "4", "3", "7" };
            string[] linie2 = { "7", "2", "33", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "1" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }
        [Fact]
        public void Test15()
        {
            string[] linie1 = { "8", "5", "9", "6", "1", "2", "4", "3", "7" };
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "$^", "2", "9", "8", "1", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "1" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }
        [Fact]
        public void Test16()
        { 
            string[][] tabelaSudoku = new string[9][];

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }
        [Fact]
        public void Test17()
        {
            string[][] tabelaSudoku = new string[2][];

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }
        [Fact]
        public void Test18()
        {
            string[][] tabelaSudoku = null;

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }
        [Fact]
        public void Test19()
        {
            string[] linie1 = { "", "5", "9", "6", "1", "2", "4", "3", "7" };
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "1" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }
        [Fact]
        public void Test20()
        {
            string[] linie1 = { "8", null, "9", "6", "1", "2", "4", "3", "7" };
            string[] linie2 = { "7", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "1" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }
        [Fact]
        public void Test21()
        {
            string[] linie1 = { "8", "5", "9", "6", "1", "2", "4", "3", "7" };
            string[] linie2 = { " ", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "8", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "1" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }
        [Fact]
        public void Test22()
        {
            string[] linie1 = { "8", "5", "9", "6", "1", "2", "4", "3", "7" };
            string[] linie2 = { " ", "2", "3", "8", "5", "4", "1", "6", "9" };
            string[] linie3 = { "1", "6", "4", "3", "7", "9", "5", "2", "8" };
            string[] linie4 = { "9", "8", "6", "1", "4", "7", "3", "5", "2" };
            string[] linie5 = { "3", "7", "5", "2", "6", "\n", "9", "1", "4" };
            string[] linie6 = { "2", "4", "1", "5", "9", "3", "7", "8", "6" };
            string[] linie7 = { "4", "3", "2", "9", "8", "1", "6", "7", "5" };
            string[] linie8 = { "6", "1", "7", "4", "2", "5", "8", "9", "3" };
            string[] linie9 = { "5", "9", "8", "7", "3", "6", "2", "4", "1" };

            string[][] tabelaSudoku = { linie1, linie2, linie3, linie4, linie5, linie6, linie7, linie8, linie9 };

            Assert.False(ValidareSudoku.AreFormatCorect(tabelaSudoku));
        }
    }
}