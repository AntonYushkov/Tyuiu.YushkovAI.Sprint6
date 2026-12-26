using System.Reflection;

namespace Tyuiu.YushkovAI.Sprint6.Task7.V16
{
    public class FormHelp : Form
    {
        public FormHelp()
        {
            Text = "О программе";
            ClientSize = new Size(760, 430);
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
                Padding = new Padding(24, 24, 24, 60)
            };

            Font font = new Font("Segoe UI", 11F);
            int y = 28;
            void AddLine(string text)
            {
                Label label = new Label
                {
                    AutoSize = true,
                    Font = font,
                    Location = new Point(24, y),
                    Text = text
                };
                textPanel.Controls.Add(label);
                y += 34;
            }

            AddLine("Разработчик: Юшков Антон Ильич");
            AddLine("Группа: ПКТб-26-1");
            AddLine("Программа разработана в среде изучаемого языка C#");
            y += 18;
            AddLine("Тюменский индустриальный университет © 2023");
            AddLine("Высшая школа цифровых технологий © 2023");
            AddLine("Тюмень, ТИУ, Sprint6 Task7V16");

            Button ok = new Button
            {
                Text = "ОК",
                Size = new Size(110, 34),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                DialogResult = DialogResult.OK
            };
            ok.Location = new Point(ClientSize.Width - ok.Width - 24, ClientSize.Height - ok.Height - 20);
            AcceptButton = ok;
            CancelButton = ok;

            Controls.Add(textPanel);
            Controls.Add(picture);
            Controls.Add(ok);
            ok.BringToFront();
        }
    }
}
