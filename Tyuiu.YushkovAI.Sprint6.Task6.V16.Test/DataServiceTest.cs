using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YushkovAI.Sprint6.Task6.V16.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task6.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ReturnWordsContainingLowercaseLatinB()
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "sun  book\ncab\tBlue\r\nbubble fox book");
                string result = new DataService().CollectTextFromFile(path);

                Assert.AreEqual("book cab bubble book", result);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void ReturnEmptyStringWhenNoWordMatches()
        {
            string result = new DataService().CollectWords("Blue sky кот");

            Assert.AreEqual("", result);
        }
    }
}
