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

            char separator = ',';
            if (lines[0].Contains(';'))
            {
                separator = ';';
            }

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
                    try
                    {
                        matrix[row, column] = Convert.ToInt32(cells[column], CultureInfo.InvariantCulture);
                    }
                    catch (FormatException exception)
                    {
                        throw new FormatException($"В строке {row + 1}, столбце {column + 1} ожидается целое число.", exception);
                    }
                    catch (OverflowException exception)
                    {
                        throw new FormatException($"Число в строке {row + 1}, столбце {column + 1} выходит за пределы int.", exception);
                    }
                }
            }

            return matrix;
        }

        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            int[,] result = new int[rows, columns];
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    result[row, column] = matrix[row, column];
                }
            }

            const int fifthRow = 4;

            if (rows > fifthRow)
            {
                for (int column = 0; column < columns; column++)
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
            using (StreamWriter writer = new StreamWriter(path))
            {
                for (int row = 0; row < matrix.GetLength(0); row++)
                {
                    for (int column = 0; column < matrix.GetLength(1); column++)
                    {
                        if (column > 0)
                        {
                            writer.Write(';');
                        }

                        writer.Write(matrix[row, column].ToString(CultureInfo.InvariantCulture));
                    }

                    writer.WriteLine();
                }
            }
        }
    }
}
