using System;

namespace EducationalPlatform.Models
{
    /// <summary>
    /// Класс учебного занятия.
    /// Содержит информацию о предмете, времени, месте и преподавателе.
    /// </summary>
    public class Lesson
    {
        /// <summary>
        /// Уникальный идентификатор занятия
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Название учебного предмета
        /// </summary>
        public string SubjectName { get; private set; }

        /// <summary>
        /// Дата и время начала занятия
        /// </summary>
        public DateTime StartTime { get; private set; }

        /// <summary>
        /// Дата и время окончания занятия
        /// </summary>
        public DateTime EndTime { get; private set; }

        /// <summary>
        /// Номер аудитории
        /// </summary>
        public string Room { get; private set; }

        /// <summary>
        /// ФИО преподавателя
        /// </summary>
        public string Teacher { get; private set; }

        /// <summary>
        /// Конструктор класса Lesson.
        /// </summary>
        public Lesson(int id, string subjectName, DateTime startTime,
                     DateTime endTime, string room, string teacher)
        {
            Id = id;
            SubjectName = subjectName;
            StartTime = startTime;
            EndTime = endTime;
            Room = room;
            Teacher = teacher;
        }

        /// <summary>
        /// Создаёт копию занятия.
        /// </summary>
        public Lesson Clone()
        {
            return new Lesson(Id, SubjectName, StartTime, EndTime, Room, Teacher);
        }

        /// <summary>
        /// Возвращает строковое представление занятия.
        /// </summary>
        public override string ToString()
        {
            return $"{SubjectName} ({StartTime:dd.MM.yyyy HH:mm} - {EndTime:HH:mm}), " +
                   $"ауд. {Room}, преп. {Teacher}";
        }
    }
}