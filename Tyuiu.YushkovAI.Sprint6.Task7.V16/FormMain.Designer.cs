namespace Tyuiu.YushkovAI.Sprint6.Task7.V16
{
    partial class FormMain
    {
        private void InitializeComponent()
        {
            groupBoxTask = new GroupBox();
            labelCondition = new Label();
            groupBoxInput = new GroupBox();
            groupBoxOutput = new GroupBox();
            dataGridViewIn = new DataGridView();
            dataGridViewOut = new DataGridView();
            labelStatus = new Label();
            buttonOpen = new Button();
            buttonHelp = new Button();
            buttonSave = new Button();
            buttonCalculate = new Button();
            SuspendLayout();

            // Условие
            groupBoxTask.Location = new Point(12, 60);
            groupBoxTask.Size = new Size(948, 79);
            groupBoxTask.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxTask.Text = "Условие";
            groupBoxTask.Controls.Add(labelCondition);
            labelCondition.AutoSize = true;
            labelCondition.Location = new Point(12, 25);
            labelCondition.Text = "Открыть InPutFileTask7V16.csv и показать исходную матрицу.\r\nВ пятой строке заменить нечётные числа на −1. Сохранить результат в OutPutFileTask7.csv.";

            // Исходная матрица
            groupBoxInput.Location = new Point(12, 145);
            groupBoxInput.Size = new Size(468, 278);
            groupBoxInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBoxInput.Text = "Ввод данных";
            groupBoxInput.Controls.Add(dataGridViewIn);
            dataGridViewIn.Name = "dataGridViewIn";
            dataGridViewIn.AccessibleName = "Исходная матрица";
            dataGridViewIn.Location = new Point(12, 24);
            dataGridViewIn.Size = new Size(444, 242);
            dataGridViewIn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewIn.TabIndex = 0;
            dataGridViewIn.ReadOnly = true;
            dataGridViewIn.AllowUserToAddRows = false;
            dataGridViewIn.AllowUserToDeleteRows = false;
            dataGridViewIn.AllowUserToResizeRows = false;
            dataGridViewIn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewIn.RowHeadersWidth = 45;
            dataGridViewIn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            // Результат
            groupBoxOutput.Location = new Point(492, 145);
            groupBoxOutput.Size = new Size(468, 278);
            groupBoxOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxOutput.Text = "Вывод данных";
            groupBoxOutput.Controls.Add(dataGridViewOut);
            dataGridViewOut.Name = "dataGridViewOut";
            dataGridViewOut.AccessibleName = "Матрица после обработки";
            dataGridViewOut.Location = new Point(12, 24);
            dataGridViewOut.Size = new Size(444, 242);
            dataGridViewOut.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewOut.TabIndex = 0;
            dataGridViewOut.ReadOnly = true;
            dataGridViewOut.AllowUserToAddRows = false;
            dataGridViewOut.AllowUserToDeleteRows = false;
            dataGridViewOut.AllowUserToResizeRows = false;
            dataGridViewOut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut.RowHeadersWidth = 45;
            dataGridViewOut.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            // Выбрать файл
            buttonOpen.Name = "buttonOpen";
            buttonOpen.Location = new Point(12, 12);
            buttonOpen.Size = new Size(126, 38);
            buttonOpen.TabIndex = 0;
            buttonOpen.Text = "Выбрать файл";
            buttonOpen.UseVisualStyleBackColor = true;
            buttonOpen.Click += buttonOpen_Click;

            // Справка
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Location = new Point(832, 12);
            buttonHelp.Size = new Size(128, 38);
            buttonHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp.TabIndex = 3;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;

            // Сохранить результат
            buttonSave.Name = "buttonSave";
            buttonSave.Location = new Point(294, 12);
            buttonSave.Size = new Size(128, 38);
            buttonSave.TabIndex = 2;
            buttonSave.Text = "Сохранить…";
            buttonSave.Enabled = false;
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;

            // Выполнить расчёт
            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Location = new Point(144, 12);
            buttonCalculate.Size = new Size(144, 38);
            buttonCalculate.TabIndex = 1;
            buttonCalculate.Text = "Выполнить";
            buttonCalculate.Enabled = false;
            buttonCalculate.UseVisualStyleBackColor = true;
            buttonCalculate.Click += buttonCalculate_Click;

            // Строка состояния
            labelStatus.Location = new Point(12, 427);
            labelStatus.Size = new Size(948, 26);
            labelStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelStatus.Text = "Выберите исходный файл.";
            labelStatus.TextAlign = ContentAlignment.MiddleLeft;

            // Главное окно
            AcceptButton = buttonCalculate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(972, 460);
            Controls.AddRange(new Control[]
            {
                groupBoxTask, groupBoxInput, groupBoxOutput, labelStatus,
                buttonOpen, buttonHelp, buttonSave, buttonCalculate
            });
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Задание 7 | Вариант 16 | Юшков А. И.";
            ResumeLayout(false);
        }

        private GroupBox groupBoxTask;
        private Label labelCondition;
        private GroupBox groupBoxInput;
        private DataGridView dataGridViewIn;
        private GroupBox groupBoxOutput;
        private DataGridView dataGridViewOut;
        private Button buttonOpen;
        private Button buttonHelp;
        private Button buttonSave;
        private Button buttonCalculate;
        private Label labelStatus;
    }
}
