using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YushkovAI.Sprint6.Task5.V14.Lib
{
    public class DataService : ISprint6Task5V14
    {
        public double[] LoadFromDataFile(string path)
        {
            string[] numbers = File.ReadAllText(path).Split(
                new[] { ' ', '\t', '\r', '\n', ';' }, StringSplitOptions.RemoveEmptyEntries);
            List<double> result = new List<double>();

            foreach (string number in numbers)
            {
                if (!double.TryParse(number.Replace(',', '.'), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double value) || !double.IsFinite(value))
                {
                    throw new FormatException($"Не удалось прочитать число «{number}».");
                }

                if (value >= 10)
                {
                    result.Add(Math.Round(value, 3));
                }
            }

            return result.ToArray();
        }
    }
}
