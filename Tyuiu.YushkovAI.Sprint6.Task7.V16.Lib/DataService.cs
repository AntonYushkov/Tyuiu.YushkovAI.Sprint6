using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YushkovAI.Sprint6.Task7.V16.Lib
{
    public class DataService : ISprint6Task7V16
    {
        public int[,] GetMatrix(string path)
        {
            return Calculate(ReadMatrix(path));
        }

        public int[,] ReadMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            if (lines.Length == 0)
            {
                throw new FormatException("В CSV-файле нет строк.");
            }

            char separator = lines[0].Contains(';') ? ';' : ',';
            int columns = lines[0].Split(separator).Length;
            int[,] matrix = new int[lines.Length, columns];

            for (int row = 0; row < lines.Length; row++)
            {
                string[] cells = lines[row].Split(separator);
                if (cells.Length != columns)
                {
                    throw new FormatException($"В строке {row + 1} должно быть {columns} чисел.");
                }

                for (int column = 0; column < columns; column++)
                {
                    if (!int.TryParse(cells[column], NumberStyles.Integer, CultureInfo.InvariantCulture,
                        out matrix[row, column]))
                    {
                        throw new FormatException($"В строке {row + 1}, столбце {column + 1} ожидается целое число.");
                    }
                }
            }

            return matrix;
        }

        public int[,] Calculate(int[,] matrix)
        {
            int[,] result = (int[,])matrix.Clone();
            const int fifthRow = 4;

            if (result.GetLength(0) > fifthRow)
            {
                for (int column = 0; column < result.GetLength(1); column++)
                {
                    if (result[fifthRow, column] % 2 != 0)
                    {
                        result[fifthRow, column] = -1;
                    }
                }
            }

            return result;
        }

        public void SaveMatrix(string path, int[,] matrix)
        {
            using StreamWriter writer = new StreamWriter(path);
            string[] cells = new string[matrix.GetLength(1)];

            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                for (int column = 0; column < cells.Length; column++)
                {
                    cells[column] = matrix[row, column].ToString(CultureInfo.InvariantCulture);
                }

                writer.WriteLine(string.Join(";", cells));
            }
        }
    }
}
