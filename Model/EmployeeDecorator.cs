using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Базовый декоратор сотрудника.
    /// Делегирует всё обёрнутому объекту и позволяет добавлять характеристики.
    /// </summary>
    public abstract class EmployeeDecorator : Employee
    {
        protected Employee Wrapped { get; }

        protected EmployeeDecorator(Employee employee)
            : base(GetName(employee), GetSalary(employee), GetBank(employee))
        {
            Wrapped = employee ?? throw new ArgumentNullException(nameof(employee));
        }

        private static string GetName(Employee employee) =>
            employee?.Name ?? throw new ArgumentNullException(nameof(employee));

        private static double GetSalary(Employee employee) =>
            employee?.BaseSalary ?? throw new ArgumentNullException(nameof(employee));

        private static IBankService GetBank(Employee employee) =>
            employee?.BankService ?? throw new ArgumentNullException(nameof(employee));

        public override string Name 
        {
            get => Wrapped.Name;
            set => Wrapped.Name = value;
        }

        public override double BaseSalary {
            get => Wrapped.BaseSalary;
            set => Wrapped.BaseSalary = value;
        }

        public override IBankService BankService {
            get => Wrapped.BankService;
            set => Wrapped.BankService = value;
        }

        public override string GetInfo() => Wrapped.GetInfo();

        // Важно: делегируем внутрь, чтобы смена банка у wrapped работала.
        public override double CalculateSalary() => Wrapped.CalculateSalary();
    }
}
