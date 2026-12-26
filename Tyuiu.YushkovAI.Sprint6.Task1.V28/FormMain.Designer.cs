namespace Tyuiu.YushkovAI.Sprint6.Task1.V28
{
    partial class FormMain
    {
        private GroupBox groupBoxTask;
        private Label labelCondition;
        private Label labelFormula;
        private Label labelPrecision;
        private GroupBox groupBoxInput;
        private Label labelStart;
        private TextBox textBoxStart;
        private Label labelStop;
        private TextBox textBoxStop;
        private GroupBox groupBoxOutput;
        private TextBox textBoxResult;
        private Button buttonGetHelp;
        private Button buttonCalculate;

        private void InitializeComponent()
        {
            groupBoxTask = new GroupBox();
            labelCondition = new Label();
            labelFormula = new Label();
            labelPrecision = new Label();
            groupBoxInput = new GroupBox();
            labelStart = new Label();
            textBoxStart = new TextBox();
            labelStop = new Label();
            textBoxStop = new TextBox();
            groupBoxOutput = new GroupBox();
            textBoxResult = new TextBox();
            buttonGetHelp = new Button();
            buttonCalculate = new Button();
            groupBoxTask.SuspendLayout();
            groupBoxInput.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            SuspendLayout();

            groupBoxTask.Controls.Add(labelCondition);
            groupBoxTask.Controls.Add(labelFormula);
            groupBoxTask.Controls.Add(labelPrecision);
            groupBoxTask.Location = new Point(12, 12);
            groupBoxTask.Name = "groupBoxTask";
            groupBoxTask.Size = new Size(416, 162);
            groupBoxTask.TabIndex = 0;
            groupBoxTask.TabStop = false;
            groupBoxTask.Text = "Условие";

            labelCondition.AutoSize = true;
            labelCondition.Location = new Point(12, 26);
            labelCondition.Name = "labelCondition";
            labelCondition.Text = "Вычислить значения функции на отрезке [−5; 5] с шагом 1.";

            labelFormula.AutoSize = true;
            labelFormula.Font = new Font("Cambria", 15F);
            labelFormula.Location = new Point(12, 58);
            labelFormula.Name = "labelFormula";
            labelFormula.Text = "F(x) = cos(x) + 4x / 2 − sin(x) · 3x";

            labelPrecision.AutoSize = true;
            labelPrecision.Location = new Point(12, 110);
            labelPrecision.Name = "labelPrecision";
            labelPrecision.Text = "Вывести таблицу со значениями до двух знаков после запятой.";

            groupBoxInput.Controls.Add(labelStart);
            groupBoxInput.Controls.Add(textBoxStart);
            groupBoxInput.Controls.Add(labelStop);
            groupBoxInput.Controls.Add(textBoxStop);
            groupBoxInput.Location = new Point(12, 186);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(416, 92);
            groupBoxInput.TabIndex = 1;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Ввод данных";

            labelStart.AutoSize = true;
            labelStart.Location = new Point(12, 26);
            labelStart.Name = "labelStart";
            labelStart.TabIndex = 0;
            labelStart.Text = "&Начало отрезка";

            textBoxStart.Location = new Point(12, 46);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(190, 23);
            textBoxStart.TabIndex = 1;
            textBoxStart.Text = "-5";

            labelStop.AutoSize = true;
            labelStop.Location = new Point(214, 26);
            labelStop.Name = "labelStop";
            labelStop.TabIndex = 2;
            labelStop.Text = "&Конец отрезка";

            textBoxStop.Location = new Point(214, 46);
            textBoxStop.Name = "textBoxStop";
            textBoxStop.Size = new Size(190, 23);
            textBoxStop.TabIndex = 3;
            textBoxStop.Text = "5";

            groupBoxOutput.Controls.Add(textBoxResult);
            groupBoxOutput.Location = new Point(440, 12);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(308, 312);
            groupBoxOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxOutput.TabIndex = 4;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод данных";

            textBoxResult.AccessibleName = "Таблица значений функции";
            textBoxResult.BackColor = SystemColors.Window;
            textBoxResult.Font = new Font("Consolas", 10F);
            textBoxResult.Location = new Point(12, 24);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.ScrollBars = ScrollBars.Both;
            textBoxResult.Size = new Size(284, 276);
            textBoxResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxResult.TabIndex = 0;
            textBoxResult.WordWrap = false;

            buttonGetHelp.Location = new Point(204, 292);
            buttonGetHelp.Name = "buttonGetHelp";
            buttonGetHelp.Size = new Size(104, 32);
            buttonGetHelp.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonGetHelp.TabIndex = 2;
            buttonGetHelp.Text = "Справка";
            buttonGetHelp.UseVisualStyleBackColor = true;
            buttonGetHelp.Click += buttonGetHelp_Click;

            buttonCalculate.Location = new Point(316, 292);
            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Size = new Size(112, 32);
            buttonCalculate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCalculate.TabIndex = 3;
            buttonCalculate.Text = "Выполнить";
            buttonCalculate.UseVisualStyleBackColor = true;
            buttonCalculate.Click += buttonCalculate_Click;

            AcceptButton = buttonCalculate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 336);
            Controls.Add(groupBoxTask);
            Controls.Add(groupBoxInput);
            Controls.Add(buttonGetHelp);
            Controls.Add(buttonCalculate);
            Controls.Add(groupBoxOutput);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Задание 1 | Вариант 28 | Юшков А. И.";
            groupBoxTask.ResumeLayout(false);
            groupBoxTask.PerformLayout();
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxOutput.ResumeLayout(false);
            groupBoxOutput.PerformLayout();
            ResumeLayout(false);
        }
    }
}
