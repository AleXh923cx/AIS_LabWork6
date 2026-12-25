using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public static class BankCatalog
    {
        private static readonly IBankService[] Services =
        {
            new Sberbank(),
            new Gazprombank()
        };

        public static IBankService Default => Services[0];

        public static IBankService Next(IBankService current)
        {
            var index = Array.FindIndex(Services, s => s.Name == current.Name);
            return Services[(index + 1) % Services.Length];
        }
    }
}