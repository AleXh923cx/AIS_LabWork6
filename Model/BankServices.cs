using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    // Банковские сервисы

    public class Sberbank : IBankService
    {
        public string Name => "Сбербанк";

        public double CalculateSalary(double baseSalary)
        {
            if (baseSalary < 0)
                throw new ArgumentOutOfRangeException(nameof(baseSalary));

            return baseSalary * 0.99; // комиссия 1%
        }
    }

    public class Gazprombank : IBankService
    {
        public string Name => "Газпромбанк";

        public double CalculateSalary(double baseSalary)
        {
            if (baseSalary < 0)
                throw new ArgumentOutOfRangeException(nameof(baseSalary));

            return baseSalary * 0.985; // комиссия 1,5%
        }
    }
}
