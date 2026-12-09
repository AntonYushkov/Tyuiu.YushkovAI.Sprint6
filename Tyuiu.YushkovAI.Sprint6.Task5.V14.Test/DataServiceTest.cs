using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YushkovAI.Sprint6.Task5.V14.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task5.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void FilterNumbersBeforeRounding()
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "9,9999\r\n10\r\n12,3456; -11\n10.0007\t18.25");
                double[] expected = { 10, 12.346, 10.001, 18.25 };

                CollectionAssert.AreEqual(expected, new DataService().LoadFromDataFile(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void ReturnEmptyArrayWhenAllValuesAreBelowTen()
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllLines(path, new[] { "-4", "0", "9.999" });

                CollectionAssert.AreEqual(Array.Empty<double>(), new DataService().LoadFromDataFile(path));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
