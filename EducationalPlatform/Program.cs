using System;
using EducationalPlatform.Models;
using EducationalPlatform.Notifications;

namespace EducationalPlatform
{
    /// <summary>
    /// Точка входа в приложение.
    /// Демонстрирует работу паттерна Observer для системы уведомлений расписания.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Основной метод программы.
        /// </summary>
        /// <param name="args">Аргументы командной строки</param>
        static void Main(string[] args)
        {
            Console.WriteLine("ОБРАЗОВАТЕЛЬНАЯ ПЛАТФОРМА: СИСТЕМА УВЕДОМЛЕНИЙ\n");

            // 1. Создаем субъект (Расписание)
            Schedule schedule = new Schedule();

            // 2. Создаем наблюдателей (Студентов)
            Student student1 = new Student(1, "Иванов Иван", "ivanov@uni.ru", "+79001112233");
            Student student2 = new Student(2, "Петрова Мария", "petrova@uni.ru", "+79004445566");
            Student student3 = new Student(3, "Сидоров Алексей", "sidorov@uni.ru", "+79007778899");

            // 3. Подписываем студентов на уведомления
            Console.WriteLine("ПОДПИСКА НА УВЕДОМЛЕНИЯ");
            schedule.Attach(student1);
            schedule.Attach(student2);
            schedule.Attach(student3);
            Console.WriteLine($"Всего подписчиков: {schedule.GetObserverCount()}\n");

            // 4. Добавляем занятия в расписание
            DateTime today = DateTime.Today;
            Lesson mathLesson = new Lesson(101, "Высшая математика", today.AddHours(9), today.AddHours(10.5), "305", "Смирнов А.П.");
            Lesson progLesson = new Lesson(102, "Программирование на C#", today.AddHours(11), today.AddHours(12.5), "410", "Козлова М.В.");

            Console.WriteLine("ДОБАВЛЕНИЕ ЗАНЯТИЙ");
            schedule.AddLesson(mathLesson);
            schedule.AddLesson(progLesson);

            // 5. Имитируем изменение расписания (перенос времени)
            Console.WriteLine("\nИЗМЕНЕНИЕ ВРЕМЕНИ ЗАНЯТИЯ");
            schedule.ChangeLessonTime(101, today.AddHours(10), today.AddHours(11.5));

            // 6. Имитируем смену аудитории
            Console.WriteLine("\n--- СМЕНА АУДИТОРИИ ---");
            schedule.ChangeRoom(102, "520");

            // 7. Отписка одного из студентов
            Console.WriteLine("\nОТПИСКА ОТ УВЕДОМЛЕНИЙ");
            schedule.Detach(student2);

            // 8. Отмена занятия (уведомление получат только оставшиеся подписчики)
            Console.WriteLine("\nОТМЕНА ЗАНЯТИЯ");
            schedule.CancelLesson(101);

            // 9. Проверка истории уведомлений
            Console.WriteLine("\nИСТОРИЯ УВЕДОМЛЕНИЙ");
            Console.WriteLine($"\n{student1.Name} получил {student1.GetNotificationHistory().Count} уведомлений.");
            foreach (var msg in student1.GetNotificationHistory())
            {
                Console.WriteLine($"  - {msg}");
            }

            Console.WriteLine($"\n{student2.Name} получил {student2.GetNotificationHistory().Count} уведомлений (отписался до отмены).");

            // 10. Демонстрация вспомогательных сервисов уведомлений
            Console.WriteLine("\nДОПОЛНИТЕЛЬНЫЕ КАНАЛЫ УВЕДОМЛЕНИЙ");
            var emailService = new EmailNotification();
            emailService.Send(student1.Email, "Важное изменение в расписании", "Ваше занятие по математике отменено.");

            var pushService = new PushNotification();
            pushService.Send("device_12345", "Напоминание: занятие начинается через 15 минут.");

            Console.WriteLine("\nРАБОТА СИСТЕМЫ ЗАВЕРШЕНА УСПЕШНО");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}