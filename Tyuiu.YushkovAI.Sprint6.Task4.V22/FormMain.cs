using System.Drawing.Drawing2D;
using System.Text;
using Tyuiu.YushkovAI.Sprint6.Task4.V22.Lib;

namespace Tyuiu.YushkovAI.Sprint6.Task4.V22
{
    public partial class FormMain : Form
    {
        private readonly DataService dataService = new DataService();
        private double[] values = Array.Empty<double>();
        private int startValue;

        public FormMain()
        {
            InitializeComponent();
            MinimumSize = Size;
            panelChart.Resize += (_, _) => panelChart.Invalidate();
        }

        private void buttonCalculate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBoxStart.Text, out int start) ||
                !int.TryParse(textBoxStop.Text, out int stop) || start > stop)
            {
                MessageBox.Show(this, "Введите целые границы отрезка от меньшего к большему.",
                    "Проверьте границы отрезка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            startValue = start;
            values = dataService.GetMassFunction(start, stop);
            WriteTable();
            panelChart.Invalidate();
            labelStatus.Text = "";
            buttonSave.Enabled = true;
        }

        private void WriteTable()
        {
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

        private void panelChart_Paint(object? sender, PaintEventArgs e)
        {
            if (values.Length == 0)
            {
                return;
            }

            double minimum = 0;
            double maximum = 0;
            foreach (double value in values)
            {
                minimum = Math.Min(minimum, value);
                maximum = Math.Max(maximum, value);
            }

            double yStep = Math.Max(1, Math.Ceiling((maximum - minimum) / 4));
            double yMin = Math.Floor(minimum / yStep) * yStep;
            double yMax = Math.Ceiling(maximum / yStep) * yStep;
            if (yMin == yMax)
            {
                yMax += yStep;
            }

            Rectangle plot = new Rectangle(42, 12, panelChart.ClientSize.Width - 56,
                panelChart.ClientSize.Height - 36);
            double yScale = plot.Height / (yMax - yMin);
            float xStep = values.Length > 1 ? (float)plot.Width / (values.Length - 1) : 0;
            float xOrigin = values.Length > 1 ? plot.Left : plot.Left + plot.Width / 2F;
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using Pen grid = new Pen(SystemColors.ControlLight);
            using Pen axis = new Pen(SystemColors.ControlDarkDark);
            using Pen line = new Pen(Color.RoyalBlue, 2F);
            using SolidBrush marker = new SolidBrush(Color.RoyalBlue);
            using StringFormat yLabels = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Center
            };
            using StringFormat xLabels = new StringFormat { Alignment = StringAlignment.Center };

            for (double value = yMin; value <= yMax; value += yStep)
            {
                float y = plot.Bottom - (float)((value - yMin) * yScale);
                graphics.DrawLine(value == 0 ? axis : grid, plot.Left, y, plot.Right, y);
                graphics.DrawString(value.ToString("0"), Font, SystemBrushes.ControlText,
                    plot.Left - 7, y, yLabels);
            }
            graphics.DrawLine(axis, plot.Left, plot.Top, plot.Left, plot.Bottom);

            int every = Math.Max(1, (int)Math.Ceiling((values.Length - 1) / 10.0));
            for (int index = 0; index < values.Length; index += every)
            {
                float x = xOrigin + index * xStep;
                graphics.DrawString((startValue + index).ToString(), Font,
                    SystemBrushes.ControlText, x, plot.Bottom + 3, xLabels);
            }

            PointF previous = PointF.Empty;
            for (int index = 0; index < values.Length; index++)
            {
                float x = xOrigin + index * xStep;
                float y = plot.Bottom - (float)((values[index] - yMin) * yScale);
                PointF current = new PointF(x, y);
                if (index > 0)
                {
                    graphics.DrawLine(line, previous, current);
                }
                graphics.FillEllipse(marker, x - 3, y - 3, 6, 6);
                previous = current;
            }
        }

        private void buttonSave_Click(object? sender, EventArgs e)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V22.txt");
            try
            {
                File.WriteAllText(path, string.Join("\n", values));
                labelStatus.Text = $"Файл сохранён — {path}";
            }
            catch (IOException)
            {
                labelStatus.Text = "Не удалось записать файл. Проверьте, открыт ли он в другой программе.";
            }
            catch (UnauthorizedAccessException)
            {
                labelStatus.Text = "Нет доступа к файлу. Проверьте права на запись.";
            }
        }

        private void buttonGetHelp_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(this, "Задание выполнил Юшков Антон Ильич, группа ПКТб-26-1.",
                "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
