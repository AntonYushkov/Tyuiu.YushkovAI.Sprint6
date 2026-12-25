using System.Reflection;

namespace Tyuiu.YushkovAI.Sprint6.Task7.V16
{
    public class FormHelp : Form
    {
        public FormHelp()
        {
            Text = "Справка";
            ClientSize = new Size(760, 470);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            PictureBox picture = new PictureBox
            {
                Dock = DockStyle.Left,
                Width = 280,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 245, 245),
                Padding = new Padding(10)
            };
            using (Stream? stream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("Tyuiu.YushkovAI.Sprint6.Task7.V16.Frieren.png"))
            {
                if (stream != null)
                    picture.Image = Image.FromStream(stream);
            }

            Panel textPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 24, 24, 70)
            };

            Label title = new Label
            {
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = 40,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Text = "Спринт 6 | Таск 7 | Вариант 16"
            };

            Label author = new Label
            {
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = 36,
                Font = new Font("Segoe UI", 11F, FontStyle.Italic),
                Text = "Выполнил: Юшков Антон Ильич, группа ПКТб-26-1"
            };

            Label description = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F),
                Text = "Программа открывает CSV-файл с матрицей целых чисел и показывает исходную " +
                    "матрицу в таблице. Затем в пятой строке она заменяет все нечётные числа на −1, " +
                    "показывает результат и сохраняет его в новый CSV-файл."
            };

            Button back = new Button
            {
                Text = "Назад",
                Size = new Size(110, 34),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                DialogResult = DialogResult.Cancel
            };
            back.Location = new Point(ClientSize.Width - back.Width - 24, ClientSize.Height - back.Height - 20);
            CancelButton = back;

            textPanel.Controls.Add(description);
            textPanel.Controls.Add(author);
            textPanel.Controls.Add(title);
            Controls.Add(textPanel);
            Controls.Add(picture);
            Controls.Add(back);
            back.BringToFront();
        }
    }
}
