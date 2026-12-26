using Tyuiu.YushkovAI.Sprint6.Task2.V14.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task2.V14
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
            dataGridViewFunction.Rows.Clear();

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

            double[] values;
            try
            {
                values = dataService.GetMassFunction(startValue, stopValue);
            }
            catch (OverflowException)
            {
                ShowInputError("Уменьшите длину отрезка.", textBoxStop);
                return;
            }

            for (int index = 0; index < values.Length; index++)
            {
                dataGridViewFunction.Rows.Add(startValue + index, values[index]);
            }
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
