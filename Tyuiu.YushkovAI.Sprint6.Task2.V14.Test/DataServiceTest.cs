using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YushkovAI.Sprint6.Task2.V14.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task2.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private readonly DataService dataService = new DataService();

        [TestMethod]
        public void CheckGivenRange()
        {
            double[] expected = { 19.81, 16.79, 13.87, 10.98, 7.94, 3.00, 3.23, -0.45, -3.79, -6.97, -10.00 };
            CollectionAssert.AreEqual(expected, dataService.GetMassFunction(-5, 5));
        }

        [TestMethod]
        public void CheckSingleValue()
        {
            double[] expected = { -3.79 };
            CollectionAssert.AreEqual(expected, dataService.GetMassFunction(3, 3));
        }
    }
}
