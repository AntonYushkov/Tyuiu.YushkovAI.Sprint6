using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YushkovAI.Sprint6.Task4.V22.Lib
{
    public class DataService : ISprint6Task4V22
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] values = new double[checked(stopValue - startValue + 1)];
            double denominator = 2.0;

            for (int index = 0; index < values.Length; index++)
            {
                int x = startValue + index;
                if (denominator == 0)
                {
                    values[index] = 0;
                }
                else
                {
                    double value = Math.Sin(x) + Math.Cos(2.0 * x) / denominator - 1.5 * x;
                    values[index] = Math.Round(value, 2);
                }
            }

            return values;
        }
    }
}
