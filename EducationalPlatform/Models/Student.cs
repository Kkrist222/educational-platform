using System;
using System.Collections.Generic;
using EducationalPlatform.Interfaces;

namespace EducationalPlatform.Models
{
    /// <summary>
    /// Класс студента, реализующий интерфейс наблюдателя IObserver.
    /// Студенты получают уведомления об изменениях в расписании.
    /// </summary>
    public class Student : IObserver
    {
        /// <summary>
        /// Уникальный идентификатор студента
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Имя студента
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Email адрес студента
        /// </summary>
        public string Email { get; private set; }

        /// <summary>
        /// Номер телефона студента
        /// </summary>
        public string PhoneNumber { get; private set; }

        /// <summary>
        /// Список полученных уведомлений
        /// </summary>
        private List<string> _receivedNotifications;

        /// <summary>
        /// Конструктор класса Student.
        /// </summary>
        /// <param name="id">Уникальный идентификатор студента</param>
        /// <param name="name">Имя студента</param>
        /// <param name="email">Email адрес</param>
        /// <param name="phoneNumber">Номер телефона</param>
        public Student(int id, string name, string email, string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя не может быть пустым", nameof(name));

            Id = id;
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
            _receivedNotifications = new List<string>();
        }

        /// <summary>
        /// Метод получения уведомления от расписания.
        /// Добавляет сообщение в историю и выводит в консоль.
        /// </summary>
        /// <param name="message">Текст уведомления</param>
        public void Update(string message)
        {
            _receivedNotifications.Add(message);
            Console.WriteLine($"[Студент: {Name}] Получено уведомление: {message}");
        }

        /// <summary>
        /// Получает имя студента.
        /// </summary>
        /// <returns>Имя студента</returns>
        public string GetName()
        {
            return Name;
        }

        /// <summary>
        /// Получает историю всех полученных уведомлений.
        /// </summary>
        /// <returns>Список уведомлений</returns>
        public List<string> GetNotificationHistory()
        {
            return new List<string>(_receivedNotifications);
        }

        /// <summary>
        /// Очищает историю уведомлений.
        /// </summary>
        public void ClearNotifications()
        {
            _receivedNotifications.Clear();
        }

        /// <summary>
        /// Возвращает строковое представление студента.
        /// </summary>
        /// <returns>Информация о студенте</returns>
        public override string ToString()
        {
            return $"Студент: {Name} (ID: {Id}, Email: {Email})";
        }
    }
}