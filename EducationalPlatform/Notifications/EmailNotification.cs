using System;

namespace EducationalPlatform.Notifications
{
    /// <summary>
    /// Класс для эмуляции отправки email-уведомлений.
    /// Реализует стратегию оповещения через электронную почту.
    /// </summary>
    public class EmailNotification
    {
        /// <summary>
        /// Отправляет email-уведомление студенту.
        /// </summary>
        /// <param name="email">Email адрес получателя</param>
        /// <param name="subject">Тема письма</param>
        /// <param name="message">Текст сообщения</param>
        public void Send(string email, string subject, string message)
        {
            // В реальном проекте здесь был бы вызов SMTP-клиента или API почтового сервиса
            Console.WriteLine($"[EMAIL] Отправлено на: {email}");
            Console.WriteLine($"Тема: {subject}");
            Console.WriteLine($"Текст: {message}");
            Console.WriteLine(new string('-', 50));
        }
    }
}