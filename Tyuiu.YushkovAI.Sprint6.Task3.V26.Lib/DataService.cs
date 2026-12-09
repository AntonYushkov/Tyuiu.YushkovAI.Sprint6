using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YushkovAI.Sprint6.Task3.V26.Lib
{
    public class DataService : ISprint6Task3V26
    {
        public int[,] Calculate(int[,] matrix)
        {
            int[,] result = (int[,])matrix.Clone();
            const int thirdRow = 2;

            if (result.GetLength(0) > thirdRow)
            {
                for (int column = 0; column < result.GetLength(1); column++)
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
