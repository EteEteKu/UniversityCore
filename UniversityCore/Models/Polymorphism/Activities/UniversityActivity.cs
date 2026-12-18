using System;
using System.Collections.Generic;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Activities
{
    public class UniversityActivity
    {
        private static int _idCounter = 1;

        public string ActivityId { get; }
        public string Title { get; set; }
        public DateTime ScheduledTime { get; set; }
        public Classroom Location { get; set; }
        public string Status { get; set; }

        public UniversityActivity(string title)
        {
            ActivityId = $"ACT-{_idCounter++}";
            Title = title;
            Status = "Created";
        }

        public virtual bool Schedule(DateTime when, Classroom where)
        {

            ScheduledTime = when;
            Location = where;
            Status = "Scheduled";

            Console.WriteLine($"[{Title}] Запланировано на {when:dd.MM.yyyy HH:mm} в ауд. {where.RoomNumber}");
            return true;
        }

        public virtual bool Cancel(string reason)
        {
            if (Status == "Cancelled") return false;

            Status = "Cancelled";
            Console.WriteLine($"[{Title}] ОТМЕНЕНО. Причина: {reason}");
            return true;
        }

        public virtual List<Person> GetParticipants()
        {
            return new List<Person>();
        }

        public virtual void SendNotifications()
        {
            var participants = GetParticipants();
            if (participants.Count == 0)
            {
                Console.WriteLine($"[{Title}] Нет участников для оповещения.");
                return;
            }

            Console.WriteLine($"[{Title}] Рассылка уведомлений ({participants.Count} чел.):");
            foreach (Person person in participants)
            {
                Console.WriteLine($"  -> Уведомление отправлено: {person.FirstName} {person.LastName}");
            }
        }

        public virtual string GetActivityInfo()
        {
            string loc = Location != null ? $"ауд. {Location.RoomNumber}" : "место не назначено";
            string time = ScheduledTime != DateTime.MinValue ? ScheduledTime.ToString("dd.MM.yyyy HH:mm") : "время не назначено";
            return $"[{ActivityId}] {Title} | Статус: {Status} | Время: {time} | Место: {loc}";
        }

        public void LogActivity()
        {
            Console.WriteLine($"[LOG {DateTime.Now:HH:mm:ss}] {ActivityId} | {Title} | {Status}");
        }
    }
}