using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YushkovAI.Sprint6.Task1.V28.Lib
{
    public class DataService : ISprint6Task1V28
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int length = checked(stopValue - startValue + 1);
            double[] values = new double[length];

            for (int index = 0; index < values.Length; index++)
            {
                int x = startValue + index;
                double denominator = 2.0;
                if (denominator == 0)
                {
                    values[index] = 0;
                }
                else
                {
                    double value = Math.Cos(x) + 4.0 * x / denominator - Math.Sin(x) * 3 * x;
                    values[index] = Math.Round(value, 2);
                }
            }

            return values;
        }
    }
}
