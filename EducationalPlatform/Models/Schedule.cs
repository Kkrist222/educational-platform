using System;
using System.Collections.Generic;
using EducationalPlatform.Interfaces;
using EducationalPlatform.Enums;

namespace EducationalPlatform.Models
{
    /// <summary>
    /// Класс расписания занятий, реализующий интерфейс субъекта ISubject.
    /// Уведомляет студентов об изменениях в расписании (паттерн Observer).
    /// </summary>
    public class Schedule : ISubject
    {
        /// <summary>
        /// Список наблюдателей (студентов)
        /// </summary>
        private List<IObserver> _observers;

        /// <summary>
        /// Список занятий в расписании
        /// </summary>
        private List<Lesson> _lessons;

        /// <summary>
        /// Конструктор класса Schedule.
        /// Инициализирует пустые списки наблюдателей и занятий.
        /// </summary>
        public Schedule()
        {
            _observers = new List<IObserver>();
            _lessons = new List<Lesson>();
        }

        /// <summary>
        /// Добавляет наблюдателя (студента) в список рассылки.
        /// </summary>
        /// <param name="observer">Наблюдатель для добавления</param>
        public void Attach(IObserver observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
                Console.WriteLine($"Студент {observer.GetName()} подписан на уведомления расписания.");
            }
        }

        /// <summary>
        /// Удаляет наблюдателя из списка рассылки.
        /// </summary>
        /// <param name="observer">Наблюдатель для удаления</param>
        public void Detach(IObserver observer)
        {
            if (_observers.Remove(observer))
            {
                Console.WriteLine($"Студент {observer.GetName()} отписан от уведомлений расписания.");
            }
        }

        /// <summary>
        /// Уведомляет всех подписчиков об изменении.
        /// </summary>
        /// <param name="message">Сообщение для отправки</param>
        public void Notify(string message)
        {
            Console.WriteLine($"\n=== Рассылка уведомлений ===");
            foreach (var observer in _observers)
            {
                observer.Update(message);
            }
            Console.WriteLine($"=== Уведомления отправлены ({_observers.Count} получателей) ===\n");
        }

        /// <summary>
        /// Добавляет новое занятие в расписание и уведомляет студентов.
        /// </summary>
        /// <param name="lesson">Занятие для добавления</param>
        public void AddLesson(Lesson lesson)
        {
            _lessons.Add(lesson);
            string message = $"ДОБАВЛЕНО: {lesson}";
            Notify(message);
        }

        /// <summary>
        /// Изменяет время занятия и уведомляет студентов.
        /// </summary>
        /// <param name="lessonId">ID занятия</param>
        /// <param name="newStartTime">Новое время начала</param>
        /// <param name="newEndTime">Новое время окончания</param>
        public void ChangeLessonTime(int lessonId, DateTime newStartTime, DateTime newEndTime)
        {
            var lesson = _lessons.Find(l => l.Id == lessonId);
            if (lesson != null)
            {
                string message = $"ИЗМЕНЕНИЕ ВРЕМЕНИ: {lesson.SubjectName} " +
                    $"перенесено с {lesson.StartTime:HH:mm} на {newStartTime:HH:mm}";
                Notify(message);
            }
        }

        /// <summary>
        /// Изменяет аудиторию занятия и уведомляет студентов.
        /// </summary>
        /// <param name="lessonId">ID занятия</param>
        /// <param name="newRoom">Новая аудитория</param>
        public void ChangeRoom(int lessonId, string newRoom)
        {
            var lesson = _lessons.Find(l => l.Id == lessonId);
            if (lesson != null)
            {
                string message = $"ИЗМЕНЕНИЕ АУДИТОРИИ: {lesson.SubjectName} " +
                    $"теперь в ауд. {newRoom} (было {lesson.Room})";
                Notify(message);
            }
        }

        /// <summary>
        /// Отменяет занятие и уведомляет студентов.
        /// </summary>
        /// <param name="lessonId">ID занятия для отмены</param>
        public void CancelLesson(int lessonId)
        {
            var lesson = _lessons.Find(l => l.Id == lessonId);
            if (lesson != null)
            {
                string message = $"ОТМЕНА: Занятие {lesson.SubjectName} " +
                    $"({lesson.StartTime:dd.MM.yyyy}) отменено";
                _lessons.Remove(lesson);
                Notify(message);
            }
        }

        /// <summary>
        /// Получает список всех занятий.
        /// </summary>
        /// <returns>Список занятий</returns>
        public List<Lesson> GetLessons()
        {
            return new List<Lesson>(_lessons);
        }

        /// <summary>
        /// Получает количество подписчиков.
        /// </summary>
        /// <returns>Количество наблюдателей</returns>
        public int GetObserverCount()
        {
            return _observers.Count;
        }
    }
}