using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YushkovAI.Sprint6.Task7.V16.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task7.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ReplaceOddNumbersOnlyInFifthRow()
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllLines(path, new[]
                {
                    "1;2;3;4",
                    "4;6;8;10",
                    "-5;0;2;9",
                    "2;-3;4;6",
                    "5;-7;0;-8",
                    "7;8;9;10"
                });
                DataService dataService = new DataService();
                int[,] expected =
                {
                    { 1, 2, 3, 4 },
                    { 4, 6, 8, 10 },
                    { -5, 0, 2, 9 },
                    { 2, -3, 4, 6 },
                    { -1, -1, 0, -8 },
                    { 7, 8, 9, 10 }
                };

                int[,] result = dataService.GetMatrix(path);
                CollectionAssert.AreEqual(expected, result);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void SaveResultAsSemicolonSeparatedCsv()
        {
            string path = Path.GetTempFileName();
            try
            {
                int[,] matrix = { { 1, -2 }, { 0, -1 } };
                DataService dataService = new DataService();

                dataService.SaveMatrix(path, matrix);

                CollectionAssert.AreEqual(new[] { "1;-2", "0;-1" }, File.ReadAllLines(path));
                CollectionAssert.AreEqual(matrix, dataService.ReadMatrix(path));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
