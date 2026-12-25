namespace View
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelTop;
        private Label lblRole;
        private ComboBox cmbRole;
        private Label lblName;
        private TextBox txtName;
        private Label lblSalary;
        private NumericUpDown numSalary;
        private Button btnAdd;

        private DataGridView dgvEmployees;

        private Panel panelBottom;
        private Button btnAddEnglish;
        private Button btnAddDegree;
        private Button btnChangeBank;
        private Label lblStatus;

        private Label lblExamTitle;
        private TextBox txtExamTitle;
        private Label lblExamYear;
        private NumericUpDown numExamYear;

        private Label lblScienceArea;
        private TextBox txtScienceArea;
        private Label lblDissertation;
        private TextBox txtDissertationTitle;
        private Label lblDegreeYear;
        private NumericUpDown numDegreeYear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTop = new Panel();
            lblRole = new Label();
            cmbRole = new ComboBox();
            lblName = new Label();
            txtName = new TextBox();
            lblSalary = new Label();
            numSalary = new NumericUpDown();
            btnAdd = new Button();
            dgvEmployees = new DataGridView();
            panelBottom = new Panel();
            btnAddEnglish = new Button();
            btnAddDegree = new Button();
            btnChangeBank = new Button();
            lblStatus = new Label();

            lblExamTitle = new Label();
            txtExamTitle = new TextBox();
            lblExamYear = new Label();
            numExamYear = new NumericUpDown();

            lblScienceArea = new Label();
            txtScienceArea = new TextBox();
            lblDissertation = new Label();
            txtDissertationTitle = new TextBox();
            lblDegreeYear = new Label();
            numDegreeYear = new NumericUpDown();

            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSalary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            panelBottom.SuspendLayout();
            SuspendLayout();

            // panelTop
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 52;
            panelTop.Padding = new Padding(8);

            lblRole.AutoSize = true;
            lblRole.Location = new Point(10, 17);
            lblRole.Text = "Должность:";

            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Location = new Point(85, 13);
            cmbRole.Width = 120;
            cmbRole.Items.AddRange(new object[] { "Инженер", "Менеджер", "Учёный" });

            lblName.AutoSize = true;
            lblName.Location = new Point(215, 17);
            lblName.Text = "Имя:";

            txtName.Location = new Point(255, 13);
            txtName.Width = 140;

            lblSalary.AutoSize = true;
            lblSalary.Location = new Point(405, 17);
            lblSalary.Text = "Оклад:";

            numSalary.Location = new Point(450, 13);
            numSalary.Width = 110;
            numSalary.Maximum = 10_000_000;
            numSalary.Minimum = 0;
            numSalary.DecimalPlaces = 2;
            numSalary.Increment = 1000;
            numSalary.Value = 50_000;

            btnAdd.Location = new Point(575, 11);
            btnAdd.Width = 90;
            btnAdd.Height = 28;
            btnAdd.Text = "Добавить";
            btnAdd.Click += btnAdd_Click;

            panelTop.Controls.AddRange(new Control[]
            {
                lblRole, cmbRole, lblName, txtName, lblSalary, numSalary, btnAdd
            });

            // dgvEmployees
            dgvEmployees.Dock = DockStyle.Fill;
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AllowUserToDeleteRows = false;
            dgvEmployees.AutoGenerateColumns = false;
            dgvEmployees.ReadOnly = true;
            dgvEmployees.RowHeadersVisible = false;
            dgvEmployees.MultiSelect = false;
            dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.BackgroundColor = SystemColors.Window;
            dgvEmployees.BorderStyle = BorderStyle.FixedSingle;
            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colName", HeaderText = "Имя", FillWeight = 15 });
            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colInfo", HeaderText = "Должность и характеристики", FillWeight = 45 });
            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colBank", HeaderText = "Банк", FillWeight = 12 });
            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colBase", HeaderText = "Оклад", FillWeight = 14 });
            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colPay", HeaderText = "К выплате", FillWeight = 14 });

            // panelBottom
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Height = 156;
            panelBottom.Padding = new Padding(8);

            btnAddEnglish.Location = new Point(10, 10);
            btnAddEnglish.Width = 165;
            btnAddEnglish.Height = 28;
            btnAddEnglish.Text = "Английский Intermediate";
            btnAddEnglish.Click += btnAddEnglish_Click;

            btnAddDegree.Location = new Point(185, 10);
            btnAddDegree.Width = 150;
            btnAddDegree.Height = 28;
            btnAddDegree.Text = "Учёная степень";
            btnAddDegree.Click += btnAddDegree_Click;

            btnChangeBank.Location = new Point(345, 10);
            btnChangeBank.Width = 140;
            btnChangeBank.Height = 28;
            btnChangeBank.Text = "Сменить банк";
            btnChangeBank.Click += btnChangeBank_Click;

            lblStatus.AutoSize = false;
            lblStatus.Location = new Point(10, 116);
            lblStatus.Width = 860;
            lblStatus.Height = 32;
            lblStatus.BorderStyle = BorderStyle.FixedSingle;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Text = "Готово";

            // English
            lblExamTitle.AutoSize = true;
            lblExamTitle.Location = new Point(10, 48);
            lblExamTitle.Text = "Экзамен:";

            txtExamTitle.Location = new Point(80, 44);
            txtExamTitle.Width = 120;

            lblExamYear.AutoSize = true;
            lblExamYear.Location = new Point(210, 48);
            lblExamYear.Text = "Год:";

            numExamYear.Location = new Point(250, 44);
            numExamYear.Width = 70;
            numExamYear.Minimum = 1900;
            numExamYear.Maximum = DateTime.Now.Year + 1;
            numExamYear.Value = DateTime.Now.Year;

            // Science
            lblScienceArea.AutoSize = true;
            lblScienceArea.Location = new Point(10, 82);
            lblScienceArea.Text = "Область:";

            txtScienceArea.Location = new Point(80, 78);
            txtScienceArea.Width = 130;

            lblDissertation.AutoSize = true;
            lblDissertation.Location = new Point(220, 82);
            lblDissertation.Text = "Тема:";

            txtDissertationTitle.Location = new Point(265, 78);
            txtDissertationTitle.Width = 220;

            lblDegreeYear.AutoSize = true;
            lblDegreeYear.Location = new Point(495, 82);
            lblDegreeYear.Text = "Год:";

            numDegreeYear.Location = new Point(535, 78);
            numDegreeYear.Width = 70;
            numDegreeYear.Minimum = 1900;
            numDegreeYear.Maximum = DateTime.Now.Year + 1;
            numDegreeYear.Value = DateTime.Now.Year;

            panelBottom.Controls.AddRange(new Control[]
            {
                btnAddEnglish, btnAddDegree, btnChangeBank, lblStatus,
                lblExamTitle, txtExamTitle, lblExamYear, numExamYear,
                lblScienceArea, txtScienceArea, lblDissertation, txtDissertationTitle,
                lblDegreeYear, numDegreeYear
            });

            // MainForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            MinimumSize = new Size(700, 400);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Практическая работа №6 — Сотрудники (Декоратор + Стратегия)";

            // Fill добавляется первым, затем края — так и должно быть
            Controls.Add(dgvEmployees);
            Controls.Add(panelTop);
            Controls.Add(panelBottom);

            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSalary).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            panelBottom.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}