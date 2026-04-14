namespace EducationalPlatform.Enums
{
    /// <summary>
    /// Перечисление типов уведомлений об изменениях в расписании.
    /// Используется для классификации событий, на которые подписаны студенты.
    /// </summary>
    public enum NotificationType
    {
        /// <summary>
        /// Изменение времени проведения занятия
        /// </summary>
        TimeChanged,

        /// <summary>
        /// Изменение аудитории
        /// </summary>
        RoomChanged,

        /// <summary>
        /// Отмена занятия
        /// </summary>
        Cancelled,

        /// <summary>
        /// Добавление нового занятия
        /// </summary>
        Added,

        /// <summary>
        /// Изменение преподавателя
        /// </summary>
        TeacherChanged
    }
}