using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Базовый класс сотрудника.
    /// </summary>
    public abstract class Empolyee
    {
        /// <summary>
        /// Имя сотрудника.
        /// </summary>
        public virtual string Name { get; set; }
        /// <summary>
        /// Базовая зарплата сотрудника.
        /// </summary>
        public virtual double BaseSalary { get; set; }
        /// <summary>
        /// Банковский сервис у сотрудника.
        /// </summary>
        public virtual IBankService BankService { get; set; }

        protected Empolyee(string name, double baseSalary, IBankService bankService)
        {
            Name = name;
            BaseSalary = baseSalary;
            BankService = bankService ?? 
                throw new ArgumentNullException(nameof(bankService));
        }

        /// <summary>
        /// Зарплата с учётом текущей банковской стратегии.
        /// </summary>
        /// <returns></returns>
        public virtual double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }
    }
}
