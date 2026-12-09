using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YushkovAI.Sprint6.Task0.V30.Lib
{
    public class DataService : ISprint6Task0V30
    {
        public double Calculate(int x)
        {
            double radicand = x + 3.0;
            if (radicand == 0)
            {
                return 0;
            }

            return Math.Round(x * Math.Sqrt(radicand), 3);
        }
    }
}
