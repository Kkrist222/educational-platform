using System;

namespace EducationalPlatform.Notifications
{
    /// <summary>
    /// Класс для эмуляции отправки Push-уведомлений.
    /// Реализует стратегию оповещения через мобильное приложение.
    /// </summary>
    public class PushNotification
    {
        /// <summary>
        /// Отправляет Push-уведомление на устройство студента.
        /// </summary>
        /// <param name="deviceId">Уникальный идентификатор устройства</param>
        /// <param name="message">Текст уведомления</param>
        public void Send(string deviceId, string message)
        {
            // В реальном проекте здесь был бы вызов Firebase Cloud Messaging или аналога
            Console.WriteLine($"[PUSH] Отправлено на устройство: {deviceId}");
            Console.WriteLine($"Текст: {message}");
            Console.WriteLine(new string('-', 50));
        }
    }
}