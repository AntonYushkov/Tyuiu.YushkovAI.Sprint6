namespace Tyuiu.YushkovAI.Sprint6.Task4.V22
{
    partial class FormMain
    {
        private GroupBox groupBoxTask;
        private Label labelCondition;
        private Label labelFormula;
        private GroupBox groupBoxGraph;
        private Panel panelChart;
        private GroupBox groupBoxInput;
        private Label labelStart;
        private TextBox textBoxStart;
        private Label labelStop;
        private TextBox textBoxStop;
        private GroupBox groupBoxOutput;
        private TextBox textBoxResult;
        private Button buttonGetHelp;
        private Button buttonSave;
        private Button buttonCalculate;
        private Label labelStatus;

        private void InitializeComponent()
        {
            groupBoxTask = new GroupBox();
            labelCondition = new Label();
            labelFormula = new Label();
            groupBoxGraph = new GroupBox();
            panelChart = new Panel();
            groupBoxInput = new GroupBox();
            labelStart = new Label();
            textBoxStart = new TextBox();
            labelStop = new Label();
            textBoxStop = new TextBox();
            groupBoxOutput = new GroupBox();
            textBoxResult = new TextBox();
            buttonGetHelp = new Button();
            buttonSave = new Button();
            buttonCalculate = new Button();
            labelStatus = new Label();
            groupBoxTask.SuspendLayout();
            groupBoxGraph.SuspendLayout();
            groupBoxInput.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            SuspendLayout();

            groupBoxTask.Name = "groupBoxTask";
            groupBoxTask.Controls.Add(labelCondition);
            groupBoxTask.Controls.Add(labelFormula);
            groupBoxTask.Location = new Point(12, 12);
            groupBoxTask.Size = new Size(484, 100);
            groupBoxTask.TabIndex = 0;
            groupBoxTask.TabStop = false;
            groupBoxTask.Text = "Условие";

            labelCondition.Name = "labelCondition";
            labelCondition.AutoSize = true;
            labelCondition.Location = new Point(12, 24);
            labelCondition.Text = "Протабулировать функцию на отрезке [−5; 5] с шагом 1.";

            labelFormula.Name = "labelFormula";
            labelFormula.AutoSize = true;
            labelFormula.Font = new Font("Cambria", 15F);
            labelFormula.Location = new Point(12, 51);
            labelFormula.Text = "F(x) = sin(x) + cos(2x) / 2 − 1,5x";

            groupBoxGraph.Name = "groupBoxGraph";
            groupBoxGraph.Controls.Add(panelChart);
            groupBoxGraph.Location = new Point(12, 122);
            groupBoxGraph.Size = new Size(484, 236);
            groupBoxGraph.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBoxGraph.TabIndex = 1;
            groupBoxGraph.TabStop = false;
            groupBoxGraph.Text = "График функции";

            panelChart.Name = "panelChart";
            panelChart.AccessibleName = "График значений функции";
            panelChart.BackColor = SystemColors.Window;
            panelChart.BorderStyle = BorderStyle.FixedSingle;
            panelChart.Location = new Point(12, 23);
            panelChart.Size = new Size(460, 201);
            panelChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelChart.Paint += panelChart_Paint;

            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Controls.Add(labelStart);
            groupBoxInput.Controls.Add(textBoxStart);
            groupBoxInput.Controls.Add(labelStop);
            groupBoxInput.Controls.Add(textBoxStop);
            groupBoxInput.Location = new Point(12, 368);
            groupBoxInput.Size = new Size(484, 82);
            groupBoxInput.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            groupBoxInput.TabIndex = 2;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Ввод данных";

            labelStart.Name = "labelStart";
            labelStart.AutoSize = true;
            labelStart.Location = new Point(12, 23);
            labelStart.TabIndex = 0;
            labelStart.Text = "&Начало отрезка";

            textBoxStart.Name = "textBoxStart";
            textBoxStart.Location = new Point(12, 43);
            textBoxStart.Size = new Size(224, 23);
            textBoxStart.TabIndex = 1;
            textBoxStart.Text = "-5";

            labelStop.Name = "labelStop";
            labelStop.AutoSize = true;
            labelStop.Location = new Point(248, 23);
            labelStop.TabIndex = 2;
            labelStop.Text = "&Конец отрезка";

            textBoxStop.Name = "textBoxStop";
            textBoxStop.Location = new Point(248, 43);
            textBoxStop.Size = new Size(224, 23);
            textBoxStop.TabIndex = 3;
            textBoxStop.Text = "5";

            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Controls.Add(textBoxResult);
            groupBoxOutput.Location = new Point(508, 12);
            groupBoxOutput.Size = new Size(312, 438);
            groupBoxOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxOutput.TabIndex = 3;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод данных";

            textBoxResult.Name = "textBoxResult";
            textBoxResult.AccessibleName = "Таблица значений функции";
            textBoxResult.BackColor = SystemColors.Window;
            textBoxResult.Font = new Font("Consolas", 10F);
            textBoxResult.Location = new Point(12, 23);
            textBoxResult.Multiline = true;
            textBoxResult.ReadOnly = true;
            textBoxResult.ScrollBars = ScrollBars.Both;
            textBoxResult.Size = new Size(288, 403);
            textBoxResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxResult.TabIndex = 0;
            textBoxResult.WordWrap = false;

            buttonGetHelp.Name = "buttonGetHelp";
            buttonGetHelp.BackColor = SystemColors.ActiveCaption;
            buttonGetHelp.ForeColor = SystemColors.ActiveCaptionText;
            buttonGetHelp.Location = new Point(454, 461);
            buttonGetHelp.Size = new Size(114, 34);
            buttonGetHelp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonGetHelp.TabIndex = 4;
            buttonGetHelp.Text = "Справка";
            buttonGetHelp.UseVisualStyleBackColor = false;
            buttonGetHelp.Click += buttonGetHelp_Click;

            buttonSave.Name = "buttonSave";
            buttonSave.BackColor = SystemColors.Highlight;
            buttonSave.Enabled = false;
            buttonSave.ForeColor = SystemColors.HighlightText;
            buttonSave.Location = new Point(578, 461);
            buttonSave.Size = new Size(114, 34);
            buttonSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonSave.TabIndex = 5;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = false;
            buttonSave.Click += buttonSave_Click;

            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.BackColor = Color.Lime;
            buttonCalculate.ForeColor = Color.Black;
            buttonCalculate.Location = new Point(702, 461);
            buttonCalculate.Size = new Size(118, 34);
            buttonCalculate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCalculate.TabIndex = 6;
            buttonCalculate.Text = "Выполнить";
            buttonCalculate.UseVisualStyleBackColor = false;
            buttonCalculate.Click += buttonCalculate_Click;

            labelStatus.Name = "labelStatus";
            labelStatus.AutoEllipsis = true;
            labelStatus.Location = new Point(12, 504);
            labelStatus.Size = new Size(808, 21);
            labelStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelStatus.TabIndex = 7;

            AcceptButton = buttonCalculate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 537);
            Controls.Add(groupBoxTask);
            Controls.Add(groupBoxGraph);
            Controls.Add(groupBoxInput);
            Controls.Add(groupBoxOutput);
            Controls.Add(buttonGetHelp);
            Controls.Add(buttonSave);
            Controls.Add(buttonCalculate);
            Controls.Add(labelStatus);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Задание 4 | Вариант 22 | Юшков А. И.";
            groupBoxTask.ResumeLayout(false);
            groupBoxTask.PerformLayout();
            groupBoxGraph.ResumeLayout(false);
            groupBoxGraph.PerformLayout();
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxOutput.ResumeLayout(false);
            groupBoxOutput.PerformLayout();
            ResumeLayout(false);
        }
    }
}
