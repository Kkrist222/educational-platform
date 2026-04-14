using System.Collections.Generic;
using EducationalPlatform.Interfaces;

namespace EducationalPlatform.Interfaces
{
    /// <summary>
    /// Интерфейс субъекта (Subject) для паттерна Observer.
    /// Определяет методы для управления наблюдателями.
    /// </summary>
    public interface ISubject
    {
        /// <summary>
        /// Добавляет наблюдателя в список подписчиков.
        /// </summary>
        /// <param name="observer">Наблюдатель для добавления</param>
        void Attach(IObserver observer);

        /// <summary>
        /// Удаляет наблюдателя из списка подписчиков.
        /// </summary>
        /// <param name="observer">Наблюдатель для удаления</param>
        void Detach(IObserver observer);

        /// <summary>
        /// Уведомляет всех подписчиков об изменении расписания.
        /// </summary>
        /// <param name="message">Сообщение для отправки всем наблюдателям</param>
        void Notify(string message);
    }
}