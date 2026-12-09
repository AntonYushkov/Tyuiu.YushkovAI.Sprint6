using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YushkovAI.Sprint6.Task0.V30.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task0.V30.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private readonly DataService dataService = new DataService();

        [TestMethod]
        public void CheckGivenValue()
        {
            Assert.AreEqual(7.348, dataService.Calculate(3));
        }

        [TestMethod]
        public void CheckZeroRadicand()
        {
            Assert.AreEqual(0.0, dataService.Calculate(-3));
        }
    }
}
