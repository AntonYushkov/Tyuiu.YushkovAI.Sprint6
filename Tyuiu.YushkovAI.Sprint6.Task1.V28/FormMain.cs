using System.Text;
using Tyuiu.YushkovAI.Sprint6.Task1.V28.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task1.V28
{
    public partial class FormMain : Form
    {
        private readonly DataService dataService = new DataService();

        public FormMain()
        {
            InitializeComponent();
            MinimumSize = Size;
        }

        private void buttonCalculate_Click(object? sender, EventArgs e)
        {
            textBoxResult.Clear();

            if (!int.TryParse(textBoxStart.Text, out int startValue))
            {
                ShowInputError("Введите целое число для начала отрезка.", textBoxStart);
                return;
            }

            if (!int.TryParse(textBoxStop.Text, out int stopValue))
            {
                ShowInputError("Введите целое число для конца отрезка.", textBoxStop);
                return;
            }

            if (startValue > stopValue)
            {
                ShowInputError("Конец отрезка должен быть не меньше его начала.", textBoxStop);
                return;
            }

            double[] values = dataService.GetMassFunction(startValue, stopValue);
            const string border = "+-------------+---------------+";
            StringBuilder table = new StringBuilder();
            table.AppendLine(border);
            table.AppendLine($"| {"x",11} | {"F(x)",13} |");
            table.AppendLine(border);

            for (int index = 0; index < values.Length; index++)
            {
                int x = startValue + index;
                table.AppendLine($"| {x,11} | {values[index],13:F2} |");
            }

            table.Append(border);
            textBoxResult.Text = table.ToString();
            textBoxResult.Select(0, 0);
        }

        private void ShowInputError(string message, TextBox textBox)
        {
            MessageBox.Show(this, message, "Проверьте границы отрезка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            textBox.Focus();
            textBox.SelectAll();
        }

        private void buttonGetHelp_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(this, "Задание выполнил Юшков Антон Ильич, группа ПКТб-26-1.",
                "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
