using Tyuiu.YushkovAI.Sprint6.Task0.V30.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task0.V30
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

            if (!int.TryParse(textBoxX.Text, out int x) || x < -3)
            {
                MessageBox.Show(this, "Введите целое число не меньше −3.", "Проверьте значение x",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxX.Focus();
                textBoxX.SelectAll();
                return;
            }

            textBoxResult.Text = dataService.Calculate(x).ToString("F3");
        }

        private void buttonGetHelp_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(this, "Задание выполнил Юшков Антон Ильич, группа ПКТб-26-1.",
                "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
