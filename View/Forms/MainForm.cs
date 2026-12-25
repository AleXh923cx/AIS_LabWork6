using Model;

namespace View
{
    public partial class MainForm : Form
    {
        private readonly List<Employee> _employees = new();

        public MainForm()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0;
            RefreshGrid();
        }

        // ---------- helpers ----------

        private int SelectedIndex =>
            dgvEmployees.SelectedRows.Count > 0 && dgvEmployees.SelectedRows[0].Index >= 0
                ? dgvEmployees.SelectedRows[0].Index
                : -1;

        private bool TryGetSelected(out int index, out Employee employee)
        {
            index = SelectedIndex;

            if (index < 0 || index >= _employees.Count)
            {
                MessageBox.Show(this, "Выберите сотрудника в таблице.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                employee = null!;
                return false;
            }

            employee = _employees[index];
            return true;
        }

        private void RefreshGrid(int selectIndex = -1)
        {
            dgvEmployees.Rows.Clear();

            foreach (var e in _employees)
            {
                dgvEmployees.Rows.Add(
                    e.Name,
                    e.GetInfo(),
                    e.BankService.Name,
                    e.BaseSalary.ToString("F2"),
                    e.CalculateSalary().ToString("F2"));
            }

            var toSelect = selectIndex >= 0 ? selectIndex : 0;
            if (toSelect < dgvEmployees.Rows.Count)
            {
                dgvEmployees.ClearSelection();
                dgvEmployees.Rows[toSelect].Selected = true;
            }
        }

        // ---------- actions ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(this, "Введите имя сотрудника.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var salary = (double)numSalary.Value;
            var bank = new Sberbank(); // по умолчанию — Сбербанк
            var role = cmbRole.SelectedItem?.ToString() ?? string.Empty;

            Employee emp;
            try
            {
                emp = EmployeeFactory.Create(role, name, salary, bank);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _employees.Add(emp);
            RefreshGrid(_employees.Count - 1);
            txtName.Clear();

            lblStatus.Text = $"Добавлен сотрудник: {emp.Name} | {emp.GetInfo()} | " +
                             $"{bank.Name} | к выплате: {emp.CalculateSalary():F2}";
        }

        private void btnAddEnglish_Click(object sender, EventArgs e)
        {
            if (!TryGetSelected(out var idx, out var emp))
                return;

            try
            {
                var title = txtExamTitle.Text.Trim();
                var year = (int)numExamYear.Value;

                _employees[idx] = new IntermediateEnglishCertificate(emp, title, year);
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                MessageBox.Show(this, ex.Message, "Ошибка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RefreshGrid(idx);
            lblStatus.Text = $"Добавлен английский сертификат: {_employees[idx].GetInfo()}";
        }

        private void btnAddDegree_Click(object sender, EventArgs e)
        {
            if (!TryGetSelected(out var idx, out var emp))
                return;

            try
            {
                var area = txtScienceArea.Text.Trim();
                var topic = txtDissertationTitle.Text.Trim();
                var year = (int)numDegreeYear.Value;

                _employees[idx] = new AcademicDegree(emp, area, topic, year);
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                MessageBox.Show(this, ex.Message, "Ошибка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RefreshGrid(idx);
            lblStatus.Text = $"Добавлена учёная степень: {_employees[idx].GetInfo()}";
        }

        private void btnChangeBank_Click(object sender, EventArgs e)
        {
            if (!TryGetSelected(out var idx, out var emp))
                return;

            var beforeBank = emp.BankService.Name;
            var beforePay = emp.CalculateSalary();

            emp.BankService = BankCatalog.Next(emp.BankService);

            var afterBank = emp.BankService.Name;
            var afterPay = emp.CalculateSalary();

            RefreshGrid(idx);
            lblStatus.Text = $"Банк: {beforeBank} → {afterBank} | " +
                             $"К выплате: {beforePay:F2} → {afterPay:F2}";
        }
    }
}