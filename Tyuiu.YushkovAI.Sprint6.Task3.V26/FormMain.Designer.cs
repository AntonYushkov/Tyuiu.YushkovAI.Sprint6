namespace Tyuiu.YushkovAI.Sprint6.Task3.V26
{
    partial class FormMain
    {
        private DataGridView dataGridViewInput;
        private DataGridView dataGridViewOutput;

        private void InitializeComponent()
        {
            GroupBox groupBoxTask = new GroupBox();
            Label labelCondition = new Label();
            GroupBox groupBoxInput = new GroupBox();
            GroupBox groupBoxOutput = new GroupBox();
            dataGridViewInput = new DataGridView();
            dataGridViewOutput = new DataGridView();
            Button buttonHelp = new Button();
            Button buttonCalculate = new Button();
            SuspendLayout();

            groupBoxTask.Location = new Point(12, 12);
            groupBoxTask.Size = new Size(630, 82);
            groupBoxTask.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxTask.Text = "Условие";
            groupBoxTask.Controls.Add(labelCondition);

            labelCondition.AutoSize = true;
            labelCondition.Location = new Point(12, 26);
            labelCondition.Text = "Дана матрица 5 × 5. Заменить чётные элементы третьей строки нулями.\r\nВывести исходную и полученную матрицы.";

            groupBoxInput.Location = new Point(12, 100);
            groupBoxInput.Size = new Size(312, 190);
            groupBoxInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBoxInput.Text = "Ввод данных";
            groupBoxInput.Controls.Add(dataGridViewInput);

            groupBoxOutput.Location = new Point(330, 100);
            groupBoxOutput.Size = new Size(312, 190);
            groupBoxOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxOutput.Text = "Вывод данных";
            groupBoxOutput.Controls.Add(dataGridViewOutput);

            dataGridViewInput.AccessibleName = "Исходная матрица";
            ConfigureGrid(dataGridViewInput);
            dataGridViewOutput.AccessibleName = "Полученная матрица";
            ConfigureGrid(dataGridViewOutput);
            dataGridViewOutput.ReadOnly = true;

            buttonHelp.Location = new Point(361, 302);
            buttonHelp.Size = new Size(128, 48);
            buttonHelp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonHelp.BackColor = SystemColors.ActiveCaption;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;

            buttonCalculate.Location = new Point(495, 302);
            buttonCalculate.Size = new Size(147, 48);
            buttonCalculate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCalculate.BackColor = Color.Lime;
            buttonCalculate.Text = "Выполнить";
            buttonCalculate.UseVisualStyleBackColor = false;
            buttonCalculate.Click += buttonCalculate_Click;

            AcceptButton = buttonCalculate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(654, 362);
            Controls.AddRange(new Control[] { groupBoxTask, groupBoxInput, groupBoxOutput, buttonHelp, buttonCalculate });
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Задание 3 | Вариант 26 | Юшков А. И.";
            ResumeLayout(false);
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.Location = new Point(9, 23);
            grid.Size = new Size(294, 154);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            for (int column = 1; column <= 5; column++)
            {
                DataGridViewTextBoxColumn gridColumn = new DataGridViewTextBoxColumn
                {
                    HeaderText = column.ToString(),
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                grid.Columns.Add(gridColumn);
            }
        }
    }
}
