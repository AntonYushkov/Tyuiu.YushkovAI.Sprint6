namespace Tyuiu.YushkovAI.Sprint6.Task2.V14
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
        private DataGridView dataGridViewFunction;
        private DataGridViewTextBoxColumn columnX;
        private DataGridViewTextBoxColumn columnFx;
        private Button buttonGetHelp;
        private Button buttonCalculate;

        private void InitializeComponent()
        {
            DataGridViewCellStyle styleX = new DataGridViewCellStyle();
            DataGridViewCellStyle styleFx = new DataGridViewCellStyle();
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
            dataGridViewFunction = new DataGridView();
            columnX = new DataGridViewTextBoxColumn();
            columnFx = new DataGridViewTextBoxColumn();
            buttonGetHelp = new Button();
            buttonCalculate = new Button();
            groupBoxTask.SuspendLayout();
            groupBoxInput.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction).BeginInit();
            SuspendLayout();

            groupBoxTask.Controls.Add(labelCondition);
            groupBoxTask.Controls.Add(labelFormula);
            groupBoxTask.Controls.Add(labelPrecision);
            groupBoxTask.Location = new Point(12, 12);
            groupBoxTask.Name = "groupBoxTask";
            groupBoxTask.Size = new Size(536, 254);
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
            labelFormula.Text = "F(x) = 5 − 3x + (1 + sin(x)) / (2x − 0,5)";

            labelPrecision.AutoSize = true;
            labelPrecision.Location = new Point(12, 110);
            labelPrecision.Name = "labelPrecision";
            labelPrecision.Text = "Вывести в таблице X и F(X), округлив значения до двух знаков после запятой.";

            groupBoxInput.Controls.Add(labelStart);
            groupBoxInput.Controls.Add(textBoxStart);
            groupBoxInput.Controls.Add(labelStop);
            groupBoxInput.Controls.Add(textBoxStop);
            groupBoxInput.Location = new Point(12, 272);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(238, 96);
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
            textBoxStart.Size = new Size(100, 23);
            textBoxStart.TabIndex = 1;
            textBoxStart.Text = "-5";

            labelStop.AutoSize = true;
            labelStop.Location = new Point(126, 26);
            labelStop.Name = "labelStop";
            labelStop.TabIndex = 2;
            labelStop.Text = "&Конец отрезка";

            textBoxStop.Location = new Point(126, 46);
            textBoxStop.Name = "textBoxStop";
            textBoxStop.Size = new Size(100, 23);
            textBoxStop.TabIndex = 3;
            textBoxStop.Text = "5";

            groupBoxOutput.Controls.Add(dataGridViewFunction);
            groupBoxOutput.Location = new Point(554, 12);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(180, 356);
            groupBoxOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxOutput.TabIndex = 4;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод данных";

            dataGridViewFunction.AccessibleName = "Таблица значений функции";
            dataGridViewFunction.AllowUserToAddRows = false;
            dataGridViewFunction.AllowUserToDeleteRows = false;
            dataGridViewFunction.AllowUserToResizeRows = false;
            dataGridViewFunction.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewFunction.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction.Columns.AddRange(new DataGridViewColumn[] { columnX, columnFx });
            dataGridViewFunction.Location = new Point(8, 24);
            dataGridViewFunction.Name = "dataGridViewFunction";
            dataGridViewFunction.ReadOnly = true;
            dataGridViewFunction.RowHeadersVisible = false;
            dataGridViewFunction.Size = new Size(164, 322);
            dataGridViewFunction.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewFunction.TabIndex = 0;

            styleX.Alignment = DataGridViewContentAlignment.MiddleRight;
            columnX.DefaultCellStyle = styleX;
            columnX.FillWeight = 40F;
            columnX.HeaderText = "X";
            columnX.Name = "columnX";
            columnX.ReadOnly = true;
            columnX.SortMode = DataGridViewColumnSortMode.NotSortable;

            styleFx.Alignment = DataGridViewContentAlignment.MiddleRight;
            styleFx.Format = "F2";
            columnFx.DefaultCellStyle = styleFx;
            columnFx.FillWeight = 60F;
            columnFx.HeaderText = "F(X)";
            columnFx.Name = "columnFx";
            columnFx.ReadOnly = true;
            columnFx.SortMode = DataGridViewColumnSortMode.NotSortable;

            buttonGetHelp.BackColor = SystemColors.ActiveCaption;
            buttonGetHelp.Location = new Point(259, 316);
            buttonGetHelp.Name = "buttonGetHelp";
            buttonGetHelp.Size = new Size(129, 52);
            buttonGetHelp.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonGetHelp.TabIndex = 2;
            buttonGetHelp.Text = "Справка";
            buttonGetHelp.UseVisualStyleBackColor = false;
            buttonGetHelp.Click += buttonGetHelp_Click;

            buttonCalculate.BackColor = Color.Lime;
            buttonCalculate.Location = new Point(394, 316);
            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Size = new Size(154, 52);
            buttonCalculate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCalculate.TabIndex = 3;
            buttonCalculate.Text = "Выполнить";
            buttonCalculate.UseVisualStyleBackColor = false;
            buttonCalculate.Click += buttonCalculate_Click;

            AcceptButton = buttonCalculate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(746, 380);
            Controls.Add(groupBoxTask);
            Controls.Add(groupBoxInput);
            Controls.Add(buttonGetHelp);
            Controls.Add(buttonCalculate);
            Controls.Add(groupBoxOutput);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Задание 2 | Вариант 14 | Юшков А. И.";
            groupBoxTask.ResumeLayout(false);
            groupBoxTask.PerformLayout();
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxOutput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction).EndInit();
            ResumeLayout(false);
        }
    }
}
