using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YushkovAI.Sprint6.Task3.V26.Lib
{
    public class DataService : ISprint6Task3V26
    {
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

            const int thirdRow = 2;

            if (rows > thirdRow)
            {
                for (int column = 0; column < columns; column++)
                {
                    if (result[thirdRow, column] % 2 == 0)
                    {
                        result[thirdRow, column] = 0;
                    }
                }
            }

            return result;
        }
    }
}
