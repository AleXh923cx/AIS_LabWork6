using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public static class EmployeeFactory
    {
        private static readonly Dictionary<string, Func<string, double, IBankService, Employee>>
            Creators = new()
            {
                ["Инженер"] = (name, salary, bank) => new Engineer(name, salary, bank),
                ["Менеджер"] = (name, salary, bank) => new Manager(name, salary, bank),
                ["Учёный"] = (name, salary, bank) => new Scientist(name, salary, bank)
            };

        public static Employee Create(
            string role,
            string name,
            double salary,
            IBankService bank)
        {
            if (!Creators.TryGetValue(role, out var create))
                throw new ArgumentException($"Неизвестная роль: {role}", nameof(role));

            return create(name, salary, bank);
        }
    }
}
