namespace EducationalPlatform.Interfaces
{
    /// <summary>
    /// Интерфейс наблюдателя (Observer) для паттерна Observer.
    /// Определяет методы для получения уведомлений об изменениях в расписании.
    /// </summary>
    public interface IObserver
    {
        /// <summary>
        /// Метод обновления, вызываемый субъектом при изменении расписания.
        /// </summary>
        /// <param name="message">Текст уведомления об изменении</param>
        void Update(string message);

        /// <summary>
        /// Получает имя наблюдателя (студента).
        /// </summary>
        /// <returns>Имя студента</returns>
        string GetName();
    }
}