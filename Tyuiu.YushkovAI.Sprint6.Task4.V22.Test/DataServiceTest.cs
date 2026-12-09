using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YushkovAI.Sprint6.Task4.V22.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task4.V22.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private readonly DataService dataService = new DataService();

        [TestMethod]
        public void CheckGivenRange()
        {
            double[] expected = { 8.04, 6.68, 4.84, 1.76, 0.45, 0.50, -0.87, -2.42, -3.88, -6.83, -8.88 };
            CollectionAssert.AreEqual(expected, dataService.GetMassFunction(-5, 5));
        }

        [TestMethod]
        public void CheckPositiveRange()
        {
            double[] expected = { -2.42, -3.88 };
            CollectionAssert.AreEqual(expected, dataService.GetMassFunction(2, 3));
        }
    }
}
