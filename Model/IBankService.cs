namespace Model
{
    /// <summary>
    /// Интерфейс/Стратегия банковского сервиса.
    /// </summary>
    public interface IBankService
    {
        /// <summary>
        /// Имя банковского сервиса.
        /// </summary>
        string Name { get; }
        /// <summary>
        /// Возвращает сумму к перечислению после комиссии.
        /// </summary>
        /// <param name="baseSalary">Базовая зарплата.</param>
        /// <returns>Сумма после комиссии.</returns>
        double CalculateSalary(double baseSalary);
    }
}
