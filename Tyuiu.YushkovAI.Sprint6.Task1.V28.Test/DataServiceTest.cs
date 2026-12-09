using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YushkovAI.Sprint6.Task1.V28.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task1.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private readonly DataService dataService = new DataService();

        [TestMethod]
        public void CheckGivenRange()
        {
            double[] expected = { 4.67, 0.43, -8.26, -9.87, -3.98, 1.00, 0.02, -1.87, 3.74, 16.43, 24.67 };
            CollectionAssert.AreEqual(expected, dataService.GetMassFunction(-5, 5));
        }

        [TestMethod]
        public void CheckSingleValue()
        {
            double[] expected = { 3.74 };
            CollectionAssert.AreEqual(expected, dataService.GetMassFunction(3, 3));
        }
    }
}
