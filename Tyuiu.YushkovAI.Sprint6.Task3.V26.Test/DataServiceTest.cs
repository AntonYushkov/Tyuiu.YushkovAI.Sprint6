using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YushkovAI.Sprint6.Task3.V26.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task3.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ReplaceEvenNumbersInThirdRow()
        {
            int[,] source =
            {
                { 16, 19, 17, 2, 8 },
                { -17, 8, -17, -8, 1 },
                { -7, 17, -2, 1, -3 },
                { -12, 0, -17, 15, 6 },
                { 17, -6, -17, 18, -19 }
            };
            int[,] expected =
            {
                { 16, 19, 17, 2, 8 },
                { -17, 8, -17, -8, 1 },
                { -7, 17, 0, 1, -3 },
                { -12, 0, -17, 15, 6 },
                { 17, -6, -17, 18, -19 }
            };

            int[,] result = new DataService().Calculate(source);

            CollectionAssert.AreEqual(expected, result);
            Assert.AreEqual(-2, source[2, 2]);
        }

        [TestMethod]
        public void KeepOddNumbersAndReplaceOtherEvenNumbersInThirdRow()
        {
            int[,] source = { { 2, 4, 6, 8 }, { 1, 3, 5, 7 }, { 2, -4, 0, -3 } };
            int[,] expected = { { 2, 4, 6, 8 }, { 1, 3, 5, 7 }, { 0, 0, 0, -3 } };

            CollectionAssert.AreEqual(expected, new DataService().Calculate(source));
        }
    }
}
