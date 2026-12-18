using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Декоратор: знание английского Intermediate + сертификат.
    /// </summary>
    public class IntermediateEnglishCertificate : EmployeeDecorator
    {
        /// <summary>
        /// Название экзамена
        /// </summary>
        public string ExaminationTitle { get; }
        /// <summary>
        /// Год сертификации
        /// </summary>
        public int YearOfSertificate { get; }

        public IntermediateEnglishCertificate(
            Employee employee,
            string examinationTitle,
            int yearOfSertificate)
            : base(EnsureValid(employee, examinationTitle, yearOfSertificate))
        {
            if (string.IsNullOrWhiteSpace(examinationTitle))
                throw new ArgumentException("Название сертификата не может быть пустым.",
                    nameof(examinationTitle));

            if (yearOfSertificate < 1900 || yearOfSertificate > DateTime.Now.Year + 1)
                throw new ArgumentOutOfRangeException(nameof(yearOfSertificate));

            ExaminationTitle = examinationTitle;
            YearOfSertificate = yearOfSertificate;
        }

        /// <summary>
        /// Валидирует аргументы ДО вызова base(...), чтобы:
        /// 1) исключение указывало на правильный параметр;
        /// 2) не допустить дублирования декоратора.
        /// </summary>
        private static Employee EnsureValid(
            Employee employee,
            string examinationTitle,
            int yearOfSertificate)
        {
            if (employee is null)
                throw new ArgumentNullException(nameof(employee));

            if (HasDecorator<IntermediateEnglishCertificate>(employee))
                throw new InvalidOperationException(
                    "У сотрудника уже есть сертификат английского Intermediate. " +
                    "Повторное добавление приведёт к дублированию информации в GetInfo().");

            if (string.IsNullOrWhiteSpace(examinationTitle))
                throw new ArgumentException(
                    "Название сертификата не может быть пустым.",
                    nameof(examinationTitle));

            ValidateYear(yearOfSertificate, nameof(yearOfSertificate));

            return employee;
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}; английский Intermediate, " +
                   $"сертификат: {ExaminationTitle}, год: {YearOfSertificate}";
        }
    }

    /// <summary>
    /// Декоратор: учёная степень.
    /// </summary>
    public sealed class AcademicDegree : EmployeeDecorator
    {
        /// <summary>
        /// Тема диссертации
        /// </summary>
        public string DissertationTitle { get; }
        /// <summary>
        /// Год защиты
        /// </summary>
        public int Year { get; }
        /// <summary>
        /// Область наук
        /// </summary>
        public string ScienceArea { get; }

        public AcademicDegree(
            Employee employee,
            string scienceArea,
            string dissertationTitle,
            int year)
            : base(EnsureValid(employee, scienceArea, dissertationTitle, year))
        {
            if (string.IsNullOrWhiteSpace(scienceArea))
                throw new ArgumentException("Область наук не может быть пустой.", nameof(scienceArea));

            if (string.IsNullOrWhiteSpace(dissertationTitle))
                throw new ArgumentException("Тема диссертации не может быть пустой.",
                    nameof(dissertationTitle));

            if (year < 1900 || year > DateTime.Now.Year + 1)
                throw new ArgumentOutOfRangeException(nameof(year));

            ScienceArea = scienceArea;
            DissertationTitle = dissertationTitle;
            Year = year;
        }

        private static Employee EnsureValid(
            Employee employee,
            string scienceArea,
            string dissertationTitle,
            int year)
        {
            if (employee is null)
                throw new ArgumentNullException(nameof(employee));

            if (HasDecorator<AcademicDegree>(employee))
                throw new InvalidOperationException(
                    "У сотрудника уже есть учёная степень. " +
                    "Повторное добавление приведёт к дублированию информации в GetInfo().");

            if (string.IsNullOrWhiteSpace(scienceArea))
                throw new ArgumentException(
                    "Область наук не может быть пустой.", nameof(scienceArea));

            if (string.IsNullOrWhiteSpace(dissertationTitle))
                throw new ArgumentException(
                    "Тема диссертации не может быть пустой.", nameof(dissertationTitle));

            ValidateYear(year, nameof(year));

            return employee;
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}; учёная степень: {ScienceArea}, " +
                   $"тема диссертации: {DissertationTitle}, год защиты: {Year}";
        }
    }
}
