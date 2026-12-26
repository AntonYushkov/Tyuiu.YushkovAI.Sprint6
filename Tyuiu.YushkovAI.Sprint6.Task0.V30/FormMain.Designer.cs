namespace Tyuiu.YushkovAI.Sprint6.Task0.V30
{
    partial class FormMain
    {
        private GroupBox groupBoxTask;
        private Label labelCondition;
        private Label labelFormula;
        private GroupBox groupBoxInput;
        private Label labelX;
        private TextBox textBoxX;
        private GroupBox groupBoxOutput;
        private Label labelResult;
        private TextBox textBoxResult;
        private Button buttonGetHelp;
        private Button buttonCalculate;

        private void InitializeComponent()
        {
            groupBoxTask = new GroupBox();
            labelCondition = new Label();
            labelFormula = new Label();
            groupBoxInput = new GroupBox();
            labelX = new Label();
            textBoxX = new TextBox();
            groupBoxOutput = new GroupBox();
            labelResult = new Label();
            textBoxResult = new TextBox();
            buttonGetHelp = new Button();
            buttonCalculate = new Button();
            groupBoxTask.SuspendLayout();
            groupBoxInput.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            SuspendLayout();

            groupBoxTask.Controls.Add(labelCondition);
            groupBoxTask.Controls.Add(labelFormula);
            groupBoxTask.Location = new Point(12, 12);
            groupBoxTask.Name = "groupBoxTask";
            groupBoxTask.Size = new Size(596, 114);
            groupBoxTask.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxTask.TabIndex = 0;
            groupBoxTask.TabStop = false;
            groupBoxTask.Text = "Условие";

            labelCondition.AutoSize = true;
            labelCondition.Location = new Point(12, 26);
            labelCondition.Name = "labelCondition";
            labelCondition.Text = "Вычислить значение функции и округлить до трёх знаков после запятой.";

            labelFormula.AutoSize = true;
            labelFormula.Font = new Font("Cambria", 16F);
            labelFormula.Location = new Point(12, 54);
            labelFormula.Name = "labelFormula";
            labelFormula.Text = "y(x) = x√(x + 3)";

            groupBoxInput.Controls.Add(labelX);
            groupBoxInput.Controls.Add(textBoxX);
            groupBoxInput.Location = new Point(12, 138);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(292, 92);
            groupBoxInput.TabIndex = 1;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Ввод данных";

            labelX.AutoSize = true;
            labelX.Location = new Point(12, 26);
            labelX.Name = "labelX";
            labelX.TabIndex = 0;
            labelX.Text = "&x";

            textBoxX.Location = new Point(12, 46);
            textBoxX.Name = "textBoxX";
            textBoxX.Size = new Size(268, 23);
            textBoxX.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxX.TabIndex = 1;
            textBoxX.Text = "3";

            groupBoxOutput.Controls.Add(labelResult);
            groupBoxOutput.Controls.Add(textBoxResult);
            groupBoxOutput.Location = new Point(316, 138);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(292, 92);
            groupBoxOutput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxOutput.TabIndex = 2;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод данных";

            labelResult.AutoSize = true;
            labelResult.Location = new Point(12, 26);
            labelResult.Name = "labelResult";
            labelResult.TabIndex = 0;
            labelResult.Text = "Результат";

            textBoxResult.AccessibleName = "Результат";
            textBoxResult.BackColor = SystemColors.Window;
            textBoxResult.Location = new Point(12, 46);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(268, 23);
            textBoxResult.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxResult.TabIndex = 1;

            buttonGetHelp.Location = new Point(384, 244);
            buttonGetHelp.Name = "buttonGetHelp";
            buttonGetHelp.Size = new Size(104, 32);
            buttonGetHelp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonGetHelp.TabIndex = 3;
            buttonGetHelp.Text = "Справка";
            buttonGetHelp.UseVisualStyleBackColor = true;
            buttonGetHelp.Click += buttonGetHelp_Click;

            buttonCalculate.Location = new Point(496, 244);
            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Size = new Size(112, 32);
            buttonCalculate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCalculate.TabIndex = 4;
            buttonCalculate.Text = "Выполнить";
            buttonCalculate.UseVisualStyleBackColor = true;
            buttonCalculate.Click += buttonCalculate_Click;

            AcceptButton = buttonCalculate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(620, 288);
            Controls.Add(groupBoxTask);
            Controls.Add(groupBoxInput);
            Controls.Add(groupBoxOutput);
            Controls.Add(buttonGetHelp);
            Controls.Add(buttonCalculate);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Задание 0 | Вариант 30 | Юшков А. И.";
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
