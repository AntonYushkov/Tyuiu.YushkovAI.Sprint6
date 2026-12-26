namespace Tyuiu.YushkovAI.Sprint6.Task6.V16
{
    partial class FormMain
    {
        private GroupBox groupBoxTask;
        private Label labelCondition;
        private GroupBox groupBoxInput;
        private GroupBox groupBoxOutput;
        private TextBox textBoxIn;
        private TextBox textBoxOut;
        private Label labelStatus;
        private Button buttonOpen;
        private Button buttonHelp;
        private Button buttonCalculate;

        private void InitializeComponent()
        {
            groupBoxTask = new GroupBox();
            labelCondition = new Label();
            groupBoxInput = new GroupBox();
            groupBoxOutput = new GroupBox();
            textBoxIn = new TextBox();
            textBoxOut = new TextBox();
            labelStatus = new Label();
            buttonOpen = new Button();
            buttonHelp = new Button();
            buttonCalculate = new Button();
            SuspendLayout();

            groupBoxTask.Location = new Point(12, 60);
            groupBoxTask.Size = new Size(948, 79);
            groupBoxTask.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxTask.Text = "Условие";
            groupBoxTask.Controls.Add(labelCondition);
            labelCondition.AutoSize = true;
            labelCondition.Location = new Point(12, 25);
            labelCondition.Text = "Открыть файл InPutFileTask6V16.txt и показать его содержимое.\r\nВывести в одну строку слова, содержащие строчную латинскую букву b.";

            groupBoxInput.Location = new Point(12, 145);
            groupBoxInput.Size = new Size(468, 278);
            groupBoxInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBoxInput.Text = "Ввод данных";
            groupBoxInput.Controls.Add(textBoxIn);
            textBoxIn.Name = "textBoxIn";
            textBoxIn.AccessibleName = "Исходный текст";
            textBoxIn.Location = new Point(12, 24);
            textBoxIn.Size = new Size(444, 242);
            textBoxIn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxIn.TabIndex = 0;
            textBoxIn.ReadOnly = true;
            textBoxIn.Multiline = true;
            textBoxIn.ScrollBars = ScrollBars.Vertical;
            textBoxIn.BackColor = SystemColors.Window;

            groupBoxOutput.Location = new Point(492, 145);
            groupBoxOutput.Size = new Size(468, 278);
            groupBoxOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxOutput.Text = "Вывод данных";
            groupBoxOutput.Controls.Add(textBoxOut);
            textBoxOut.Name = "textBoxOut";
            textBoxOut.AccessibleName = "Слова с буквой b";
            textBoxOut.Location = new Point(12, 24);
            textBoxOut.Size = new Size(444, 242);
            textBoxOut.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxOut.TabIndex = 0;
            textBoxOut.ReadOnly = true;
            textBoxOut.Multiline = true;
            textBoxOut.ScrollBars = ScrollBars.Vertical;
            textBoxOut.BackColor = SystemColors.Window;

            buttonOpen.Name = "buttonOpen";
            buttonOpen.Location = new Point(12, 12);
            buttonOpen.Size = new Size(126, 38);
            buttonOpen.TabIndex = 0;
            buttonOpen.Text = "Выбрать файл";
            buttonOpen.UseVisualStyleBackColor = true;
            buttonOpen.Click += buttonOpen_Click;

            buttonHelp.Name = "buttonHelp";
            buttonHelp.Location = new Point(832, 12);
            buttonHelp.Size = new Size(128, 38);
            buttonHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp.TabIndex = 2;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;

            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Location = new Point(144, 12);
            buttonCalculate.Size = new Size(144, 38);
            buttonCalculate.TabIndex = 1;
            buttonCalculate.Text = "Выполнить";
            buttonCalculate.Enabled = false;
            buttonCalculate.UseVisualStyleBackColor = true;
            buttonCalculate.Click += buttonCalculate_Click;

            labelStatus.Location = new Point(12, 427);
            labelStatus.Size = new Size(948, 26);
            labelStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelStatus.Text = "Выберите исходный файл.";
            labelStatus.TextAlign = ContentAlignment.MiddleLeft;

            AcceptButton = buttonCalculate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(972, 460);
            Controls.AddRange(new Control[]
            {
                groupBoxTask, groupBoxInput, groupBoxOutput, labelStatus,
                buttonOpen, buttonHelp, buttonCalculate
            });
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Задание 6 | Вариант 16 | Юшков А. И.";
            ResumeLayout(false);
        }
    }
}
