using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    // Роли сотрудников

    /// <summary>
    /// Инженер
    /// </summary>
    public sealed class Engineer : Employee
    {
        public Engineer(string name, double baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService)
        {
        }

        public override string GetInfo() => "Инженер";
    }

    /// <summary>
    /// Менеджер
    /// </summary>
    public sealed class Manager : Employee
    {
        public Manager(string name, double baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService)
        {
        }

        public override string GetInfo() => "Менеджер";
    }

    /// <summary>
    /// Учёный
    /// </summary>
    public sealed class Scientist : Employee
    {
        public Scientist(string name, double baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService)
        {
        }

        public override string GetInfo() => "Учёный";
    }
}
