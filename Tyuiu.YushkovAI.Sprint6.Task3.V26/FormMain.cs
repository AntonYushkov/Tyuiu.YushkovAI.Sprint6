using Tyuiu.YushkovAI.Sprint6.Task3.V26.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task3.V26
{
    public partial class FormMain : Form
    {
        private readonly DataService dataService = new DataService();

        public FormMain()
        {
            InitializeComponent();
            MinimumSize = Size;

            int[,] initialMatrix =
            {
                { 16, 19, 17, 2, 8 },
                { -17, 8, -17, -8, 1 },
                { -7, 17, -2, 1, -3 },
                { -12, 0, -17, 15, 6 },
                { 17, -6, -17, 18, -19 }
            };

            ShowMatrix(dataGridViewInput, initialMatrix);
        }

        private void buttonCalculate_Click(object? sender, EventArgs e)
        {
            dataGridViewInput.EndEdit();
            dataGridViewOutput.Rows.Clear();
            int[,] matrix = new int[dataGridViewInput.RowCount, dataGridViewInput.ColumnCount];

            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                for (int column = 0; column < matrix.GetLength(1); column++)
                {
                    DataGridViewCell cell = dataGridViewInput.Rows[row].Cells[column];
                    if (!int.TryParse(cell.Value?.ToString(), out matrix[row, column]))
                    {
                        dataGridViewInput.CurrentCell = cell;
                        dataGridViewInput.Focus();
                        MessageBox.Show(this, $"Введите целое число в строке {row + 1}, столбце {column + 1}.",
                            "Проверьте матрицу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            ShowMatrix(dataGridViewOutput, dataService.Calculate(matrix));
        }

        private static void ShowMatrix(DataGridView grid, int[,] matrix)
        {
            grid.RowCount = matrix.GetLength(0);
            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                for (int column = 0; column < matrix.GetLength(1); column++)
                {
                    grid.Rows[row].Cells[column].Value = matrix[row, column];
                }
            }
        }

        private void buttonHelp_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(this, "Задание выполнил Юшков Антон Ильич, группа ПКТб-26-1.",
                "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
