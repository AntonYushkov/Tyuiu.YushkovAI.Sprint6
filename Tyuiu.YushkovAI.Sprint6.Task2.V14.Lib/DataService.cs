using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YushkovAI.Sprint6.Task2.V14.Lib
{
    public class DataService : ISprint6Task2V14
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(stopValue, startValue);
            double[] values = new double[checked(stopValue - startValue + 1)];

            for (int index = 0; index < values.Length; index++)
            {
                int x = startValue + index;
                double denominator = 2.0 * x - 0.5;
                if (denominator == 0)
                {
                    values[index] = 0;
                    continue;
                }

                double value = 5 - 3.0 * x + (1 + Math.Sin(x)) / denominator;
                values[index] = Math.Round(value, 2);
            }

            return values;
        }
    }
}
