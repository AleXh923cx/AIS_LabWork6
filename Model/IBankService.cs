namespace Model
{
    /// <summary>
    /// Интерфейс банковского сервиса
    /// </summary>
    public interface IBankService
    {
        /// <summary>
        /// Имя банковского сервиса
        /// </summary>
        string Name { get; }
        /// <summary>
        /// Считает зарплату
        /// </summary>
        /// <param name="baseSalary">Базовая зарплата</param>
        /// <returns></returns>
        double CalculateSalary(double baseSalary);
    }
}
