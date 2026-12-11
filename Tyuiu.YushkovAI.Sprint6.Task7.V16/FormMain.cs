using Tyuiu.YushkovAI.Sprint6.Task7.V16.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task7.V16
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private readonly DataService dataService = new DataService();
        private int[,]? inputMatrix;
        private int[,]? resultMatrix;

        private void buttonOpen_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Открыть файл с матрицей",
                Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*",
                FileName = "InPutFileTask7V16.csv",
                CheckFileExists = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                inputMatrix = dataService.ReadMatrix(dialog.FileName);
                ShowMatrix(dataGridViewIn, inputMatrix);
                dataGridViewOut.Rows.Clear();
                dataGridViewOut.Columns.Clear();
                resultMatrix = null;
                buttonCalculate.Enabled = true;
                buttonSave.Enabled = false;
                labelStatus.Text = $"Загружен файл {Path.GetFileName(dialog.FileName)}";
            }
            catch (IOException exception)
            {
                MessageBox.Show(this, exception.Message, "Ошибка чтения CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException exception)
            {
                MessageBox.Show(this, exception.Message, "Ошибка чтения CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (FormatException exception)
            {
                MessageBox.Show(this, exception.Message, "Ошибка чтения CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonCalculate_Click(object? sender, EventArgs e)
        {
            if (inputMatrix == null)
            {
                return;
            }

            resultMatrix = dataService.Calculate(inputMatrix);
            ShowMatrix(dataGridViewOut, resultMatrix);
            buttonSave.Enabled = true;
            labelStatus.Text = "Результат готов к сохранению.";
        }

        private void buttonSave_Click(object? sender, EventArgs e)
        {
            if (resultMatrix == null)
            {
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Сохранить результат",
                Filter = "Файлы CSV (*.csv)|*.csv",
                FileName = "OutPutFileTask7.csv",
                DefaultExt = "csv",
                AddExtension = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                dataService.SaveMatrix(dialog.FileName, resultMatrix);
                labelStatus.Text = $"Сохранён файл {Path.GetFileName(dialog.FileName)}";
            }
            catch (IOException exception)
            {
                MessageBox.Show(this, exception.Message, "Ошибка записи CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException exception)
            {
                MessageBox.Show(this, exception.Message, "Ошибка записи CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static void ShowMatrix(DataGridView grid, int[,] matrix)
        {
            grid.Rows.Clear();
            grid.ColumnCount = matrix.GetLength(1);
            grid.RowCount = matrix.GetLength(0);

            for (int column = 0; column < grid.ColumnCount; column++)
            {
                grid.Columns[column].HeaderText = (column + 1).ToString();
                grid.Columns[column].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            for (int row = 0; row < grid.RowCount; row++)
            {
                grid.Rows[row].HeaderCell.Value = (row + 1).ToString();
                for (int column = 0; column < grid.ColumnCount; column++)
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
