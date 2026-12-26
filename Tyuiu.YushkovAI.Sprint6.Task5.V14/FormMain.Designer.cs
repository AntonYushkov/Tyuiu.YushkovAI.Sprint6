namespace Tyuiu.YushkovAI.Sprint6.Task5.V14
{
    partial class FormMain
    {
        private TextBox textBoxPath;
        private DataGridView dataGridViewResult;
        private Panel panelChart;
        private Label labelStatus;

        private void InitializeComponent()
        {
            GroupBox groupBoxTask = new GroupBox();
            Label labelCondition = new Label();
            GroupBox groupBoxInput = new GroupBox();
            GroupBox groupBoxOutput = new GroupBox();
            GroupBox groupBoxChart = new GroupBox();
            textBoxPath = new TextBox();
            dataGridViewResult = new DataGridView();
            panelChart = new Panel();
            labelStatus = new Label();
            Button buttonOpen = new Button();
            Button buttonHelp = new Button();
            Button buttonCalculate = new Button();
            SuspendLayout();

            groupBoxTask.Location = new Point(12, 12);
            groupBoxTask.Size = new Size(824, 82);
            groupBoxTask.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxTask.Text = "Условие";
            groupBoxTask.Controls.Add(labelCondition);
            labelCondition.AutoSize = true;
            labelCondition.Location = new Point(12, 23);
            labelCondition.Text = "Прочитать файл InPutFileTask5V14.txt. Вывести в таблицу все числа ≥ 10.\r\nОкруглить до трёх знаков после запятой и построить диаграмму.";

            groupBoxInput.Location = new Point(12, 100);
            groupBoxInput.Size = new Size(824, 62);
            groupBoxInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxInput.Text = "Ввод данных";
            groupBoxInput.Controls.Add(textBoxPath);
            groupBoxInput.Controls.Add(buttonOpen);
            textBoxPath.AccessibleName = "Путь к исходному файлу";
            textBoxPath.Location = new Point(12, 24);
            textBoxPath.Size = new Size(658, 23);
            textBoxPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonOpen.Location = new Point(683, 21);
            buttonOpen.Size = new Size(129, 29);
            buttonOpen.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonOpen.Text = "Выбрать файл…";
            buttonOpen.Click += buttonOpen_Click;

            groupBoxOutput.Location = new Point(12, 168);
            groupBoxOutput.Size = new Size(264, 284);
            groupBoxOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBoxOutput.Text = "Вывод данных";
            groupBoxOutput.Controls.Add(dataGridViewResult);
            dataGridViewResult.AccessibleName = "Таблица отобранных чисел";
            dataGridViewResult.Location = new Point(12, 23);
            dataGridViewResult.Size = new Size(240, 249);
            dataGridViewResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.AllowUserToDeleteRows = false;
            dataGridViewResult.RowHeadersVisible = false;
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DataGridViewTextBoxColumn numberColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "№",
                FillWeight = 35,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            DataGridViewTextBoxColumn valueColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Значение",
                FillWeight = 65,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "F3",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            };
            dataGridViewResult.Columns.AddRange(numberColumn, valueColumn);

            groupBoxChart.Location = new Point(282, 168);
            groupBoxChart.Size = new Size(554, 284);
            groupBoxChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxChart.Text = "Диаграмма значений";
            groupBoxChart.Controls.Add(panelChart);
            panelChart.AccessibleName = "Столбчатая диаграмма отобранных чисел";
            panelChart.Location = new Point(12, 23);
            panelChart.Size = new Size(530, 249);
            panelChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelChart.BackColor = SystemColors.Window;
            panelChart.BorderStyle = BorderStyle.FixedSingle;
            panelChart.Paint += panelChart_Paint;

            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(12, 477);
            labelStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonHelp.Location = new Point(551, 464);
            buttonHelp.Size = new Size(129, 43);
            buttonHelp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonHelp.BackColor = SystemColors.ActiveCaption;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;
            buttonCalculate.Location = new Point(686, 464);
            buttonCalculate.Size = new Size(150, 43);
            buttonCalculate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCalculate.BackColor = Color.Lime;
            buttonCalculate.Text = "Выполнить";
            buttonCalculate.UseVisualStyleBackColor = false;
            buttonCalculate.Click += buttonCalculate_Click;

            AcceptButton = buttonCalculate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(848, 519);
            Controls.AddRange(new Control[]
            {
                groupBoxTask, groupBoxInput, groupBoxOutput, groupBoxChart, labelStatus, buttonHelp, buttonCalculate
            });
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Задание 5 | Вариант 14 | Юшков А. И.";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
