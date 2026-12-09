using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YushkovAI.Sprint6.Task6.V16.Lib
{
    public class DataService : ISprint6Task6V16
    {
        public string CollectTextFromFile(string path)
        {
            return CollectWords(File.ReadAllText(path));
        }

        public string CollectWords(string text)
        {
            string[] words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            List<string> result = new List<string>();

            foreach (string word in words)
            {
                if (word.Contains('b'))
                {
                    result.Add(word);
                }
            }

            return string.Join(" ", result);
        }
    }
}
