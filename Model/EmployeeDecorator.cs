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

        /// <summary>
        /// Ищет в цепочке обёрток декоратор типа T.
        /// Безопасно для null: вернёт false.
        /// </summary>
        public static bool HasDecorator<T>(Employee employee)
            where T : EmployeeDecorator
        {
            if (employee is null) return false;

            var current = employee;
            while (current is EmployeeDecorator decorator)
            {
                if (current is T) return true;
                current = decorator.Wrapped; // доступно, т.к. мы внутри EmployeeDecorator
            }
            return current is T;
        }

        /// <summary>
        /// Проверка года: [1900 .. текущий+1].
        /// </summary>
        protected static void ValidateYear(int year, string paramName)
        {
            var max = DateTime.Now.Year + 1;
            if (year < 1900 || year > max)
                throw new ArgumentOutOfRangeException(
                    paramName, $"Год должен быть в диапазоне 1900..{max}.");
        }
    }
}
