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

        private Employee SelectedEmployee
        {
            get
            {
                var i = SelectedIndex;
                return i >= 0 && i < _employees.Count ? _employees[i] : null;
            }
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

        private static void Info(string msg, string title = "Действие") =>
            MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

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

            Employee emp = cmbRole.SelectedIndex switch
            {
                0 => new Engineer(name, salary, bank),
                1 => new Manager(name, salary, bank),
                2 => new Scientist(name, salary, bank),
                _ => null,
            };

            if (emp is null) return;

            _employees.Add(emp);
            RefreshGrid(_employees.Count - 1);
            txtName.Clear();

            lblStatus.Text = $"Добавлен сотрудник: {emp.Name} | {emp.GetInfo()} | " +
                             $"{bank.Name} | к выплате: {emp.CalculateSalary():F2}";
        }

        private void btnAddEnglish_Click(object sender, EventArgs e)
        {
            var idx = SelectedIndex;
            if (idx < 0)
            {
                MessageBox.Show(this, "Выберите сотрудника в таблице.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var emp = _employees[idx];

            // Ловушка джокера: не даём навесить дубль
            if (EmployeeDecorator.HasDecorator<IntermediateEnglishCertificate>(emp))
            {
                MessageBox.Show(this,
                    "У сотрудника уже есть сертификат английского Intermediate.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var before = emp.GetInfo();

            // Оборачиваем в декоратор. Английский Intermediate по условию —
            // без варианта «не Intermediate», а «подтверждающий сертификат» —
            // просто добавим разумные значения-примеры.
            _employees[idx] = new IntermediateEnglishCertificate(
                emp, "IELTS", DateTime.Now.Year);

            var after = _employees[idx].GetInfo();

            RefreshGrid(idx);
            lblStatus.Text = $"Декоратор: {before}  →  {after}";

            Info(
                $"Было GetInfo():\n  {before}\n\n" +
                $"Стало GetInfo():\n  {after}\n\n" +
                $"Зарплата не изменилась: {_employees[idx].CalculateSalary():F2}",
                "Декоратор добавлен");
        }

        private void btnAddDegree_Click(object sender, EventArgs e)
        {
            var idx = SelectedIndex;
            if (idx < 0)
            {
                MessageBox.Show(this, "Выберите сотрудника в таблице.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var emp = _employees[idx];

            if (EmployeeDecorator.HasDecorator<AcademicDegree>(emp))
            {
                MessageBox.Show(this,
                    "У сотрудника уже есть учёная степень.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var before = emp.GetInfo();

            _employees[idx] = new AcademicDegree(
                emp, "Компьютерные науки", "Методы машинного обучения", DateTime.Now.Year);

            var after = _employees[idx].GetInfo();

            RefreshGrid(idx);
            lblStatus.Text = $"Декоратор: {before}  →  {after}";

            Info(
                $"Было GetInfo():\n  {before}\n\n" +
                $"Стало GetInfo():\n  {after}",
                "Декоратор добавлен");
        }

        private void btnChangeBank_Click(object sender, EventArgs e)
        {
            var idx = SelectedIndex;
            if (idx < 0)
            {
                MessageBox.Show(this, "Выберите сотрудника в таблице.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var emp = _employees[idx];
            var beforeBank = emp.BankService.Name;
            var beforePay = emp.CalculateSalary();

            // Стратегия меняется «на лету»: у декоратора BankService
            // делегирует внутрь, поэтому присваивание протекает
            // до самого нижнего сотрудника.
            emp.BankService = emp.BankService is Sberbank
                ? (IBankService)new Gazprombank()
                : new Sberbank();

            var afterBank = emp.BankService.Name;
            var afterPay = emp.CalculateSalary();

            RefreshGrid(idx);
            lblStatus.Text = $"Банк: {beforeBank} → {afterBank} | " +
                             $"К выплате: {beforePay:F2} → {afterPay:F2}";

            Info(
                $"Стратегия сменена «на лету»:\n\n" +
                $"Банк:\n  было: {beforeBank}\n  стало: {afterBank}\n\n" +
                $"Оклад: {emp.BaseSalary:F2}\n\n" +
                $"К выплате:\n  было: {beforePay:F2}\n  стало: {afterPay:F2}",
                "Стратегия (Strategy)");
        }
    }
}