using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Model
{
    /// <summary>
    /// Базовый класс сотрудника.
    /// </summary>
    public abstract class Employee
    {
        private string _name;
        private double _baseSalary;
        private IBankService _bankService;

        protected Employee(string name, double baseSalary, IBankService bankService)
        {
            if (string.IsNullOrEmpty(name))
                throw new ArgumentException("Имя сотрудника не может быть пустым.", nameof(name));
            
            if (baseSalary < 0)
                throw new ArgumentOutOfRangeException(nameof(baseSalary));

            _name = name;
            _baseSalary = baseSalary;
            _bankService = bankService ?? throw new ArgumentNullException(nameof(bankService));
        }

        /// <summary>
        /// Имя сотрудника.
        /// </summary>
        public virtual string Name 
        { 
            get => _name;
            set => _name = string.IsNullOrEmpty(value)
                ? throw new ArgumentException("Имя сотрудника не может быть пустым.", nameof(value))
                : value;
        }
        /// <summary>
        /// Базовая зарплата сотрудника.
        /// </summary>
        public virtual double BaseSalary
        { 
            get => _baseSalary;
            set => _baseSalary = value < 0
                ? throw new ArgumentOutOfRangeException(nameof(value))
                : value; 
        }
        /// <summary>
        /// Банковский сервис у сотрудника.
        /// </summary>
        public virtual IBankService BankService
        { 
            get => _bankService; 
            set => _bankService = value ?? throw new ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Название должности + дополнительные характеристики.
        /// </summary>
        /// <returns></returns>
        public abstract string GetInfo();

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
