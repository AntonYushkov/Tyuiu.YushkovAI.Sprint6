using Tyuiu.YushkovAI.Sprint6.Task6.V16.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task6.V16
{
    public partial class FormMain : Form
    {
        private readonly DataService dataService = new DataService();

        public FormMain()
        {
            InitializeComponent();
            MinimumSize = Size;
        }

        private void buttonOpen_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Открыть текстовый файл",
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                FileName = "InPutFileTask6V16.txt",
                CheckFileExists = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                textBoxIn.Text = File.ReadAllText(dialog.FileName);
                textBoxOut.Clear();
                labelStatus.Text = $"Загружен файл {Path.GetFileName(dialog.FileName)}";
                buttonCalculate.Enabled = true;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, exception.Message, "Ошибка чтения файла",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonCalculate_Click(object? sender, EventArgs e)
        {
            textBoxOut.Text = dataService.CollectWords(textBoxIn.Text);
            labelStatus.Text = textBoxOut.TextLength == 0 ? "Слов с буквой b нет." : "Обработка завершена.";
        }

        private void buttonHelp_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(this, "Задание выполнил Юшков Антон Ильич, группа ПКТб-26-1.",
                "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
