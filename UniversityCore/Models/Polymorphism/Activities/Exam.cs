using System;
using System.Collections.Generic;
using UniversityCore.Models.Students;
using UniversityCore.Models.AcademicStaff;

namespace UniversityCore.Models.Activities
{
    public class Exam : AcademicActivity
    {
        private int _durationMinutes;
        private int _maxScore;
        private List<string> _allowedMaterials;

        public Exam(string title, Course course, Instructor instructor,
                    int durationMinutes, int maxScore, List<string> allowedMaterials = null)
            : base(title, course, instructor)
        {
            _durationMinutes = durationMinutes;
            _maxScore = maxScore;
            _allowedMaterials = allowedMaterials ?? new List<string>();
        }

        public override bool Schedule(DateTime when, Classroom where)
        {
            TimeSpan timeUntilExam = when - DateTime.Now;

            if (timeUntilExam.TotalDays < 3)
            {
                Console.WriteLine($"[{Title}] ОШИБКА: Экзамен нельзя назначить менее чем за 3 дня!");
                return false;
            }
            bool scheduled = base.Schedule(when, where);

            if (scheduled)
            {
                SendNotifications();
            }

            return scheduled;
        }

        public sealed override bool Cancel(string reason)
        {
            bool cancelled = base.Cancel(reason);

            if (cancelled)
            {
                Console.WriteLine($"[{Title}] Уведомление в деканат: Экзамен отменен. Причина: {reason}");
            }

            return cancelled;
        }

        public override List<string> GetAcademicRequirements()
        {
            var requirements = base.GetAcademicRequirements();

            requirements.Add("Строгий режим тишины");
            requirements.Add("Наличие студенческого удостоверения / пропуска");
            requirements.Add("Рассадка по одному человеку за парту");

            if (_allowedMaterials.Count > 0)
            {
                requirements.Add($"Разрешено пронести: {string.Join(", ", _allowedMaterials)}");
            }
            else
            {
                requirements.Add("Запрещено проносить любые материалы");
            }

            requirements.Add($"Максимальный балл: {_maxScore}, Продолжительность: {_durationMinutes} мин.");

            return requirements;
        }
    }
}