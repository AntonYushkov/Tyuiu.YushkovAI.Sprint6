using Tyuiu.YushkovAI.Sprint6.Task5.V14.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task5.V14
{
    public partial class FormMain : Form
    {
        private const string InputFileName = "InPutFileTask5V14.txt";
        private readonly DataService dataService = new DataService();
        private double[] values = Array.Empty<double>();

        public FormMain()
        {
            InitializeComponent();
            MinimumSize = Size;
            textBoxPath.Text = Path.Combine(@"C:\DataSprint6", InputFileName);
            panelChart.Resize += (_, _) => panelChart.Invalidate();
        }

        private void buttonOpen_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Открыть файл со значениями",
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                FileName = InputFileName,
                CheckFileExists = true
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                textBoxPath.Text = dialog.FileName;
            }
        }

        private void buttonCalculate_Click(object? sender, EventArgs e)
        {
            values = Array.Empty<double>();
            dataGridViewResult.Rows.Clear();
            labelStatus.Text = "";
            panelChart.Invalidate();

            string path = textBoxPath.Text.Trim();
            if (!File.Exists(path))
            {
                ShowFileError("Выберите существующий файл с помощью кнопки «Выбрать файл».");
                return;
            }

            try
            {
                values = dataService.LoadFromDataFile(path);
                for (int index = 0; index < values.Length; index++)
                {
                    dataGridViewResult.Rows.Add(index + 1, values[index]);
                }

                labelStatus.Text = values.Length == 0 ? "Чисел от 10 в файле нет." : $"Найдено чисел: {values.Length}";
                panelChart.Invalidate();
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or FormatException)
            {
                ShowFileError(exception.Message);
            }
        }

        private void panelChart_Paint(object? sender, PaintEventArgs e)
        {
            if (values.Length == 0)
            {
                return;
            }

            Rectangle plot = new Rectangle(76, 15, panelChart.ClientSize.Width - 92,
                panelChart.ClientSize.Height - 45);
            double maximum = values.Max();
            Graphics graphics = e.Graphics;
            using StringFormat yLabels = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Center
            };
            using StringFormat xLabels = new StringFormat { Alignment = StringAlignment.Center };

            for (int division = 0; division <= 4; division++)
            {
                float y = plot.Bottom - plot.Height * (division / 4F);
                graphics.DrawLine(SystemPens.ControlLight, plot.Left, y, plot.Right, y);
                string label = (maximum * (division / 4.0)).ToString("G5");
                graphics.DrawString(label, Font, SystemBrushes.ControlText, plot.Left - 5, y, yLabels);
            }

            graphics.DrawLine(SystemPens.ControlDarkDark, plot.Left, plot.Top, plot.Left, plot.Bottom);
            graphics.DrawLine(SystemPens.ControlDarkDark, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

            float gap = (float)plot.Width / values.Length;
            float width = Math.Min(42, gap * 0.72F);
            int labelStep = Math.Max(1, (int)Math.Ceiling(values.Length / 10.0));
            using SolidBrush bar = new SolidBrush(Color.RoyalBlue);
            for (int index = 0; index < values.Length; index++)
            {
                float x = plot.Left + (index + 0.5F) * gap;
                float height = (float)(values[index] / maximum) * plot.Height;
                graphics.FillRectangle(bar, x - width / 2F, plot.Bottom - height, width, height);

                if (index % labelStep == 0)
                {
                    graphics.DrawString((index + 1).ToString(), Font, SystemBrushes.ControlText,
                        x, plot.Bottom + 3, xLabels);
                }
            }
        }

        private void ShowFileError(string message)
        {
            MessageBox.Show(this, message, "Ошибка чтения файла", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void buttonHelp_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(this, "Задание выполнил Юшков Антон Ильич, группа ПКТб-26-1.",
                "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
