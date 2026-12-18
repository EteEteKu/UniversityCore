using System;
using System.Collections.Generic;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Activities
{
    public class Meeting : AdministrativeActivity
    {
        private List<string> _agenda;
        private List<Person> _attendees;

        public Meeting(string title, string department, bool requiredApproval,
                       List<string> agenda, List<Person> attendees)
            : base(title, department, requiredApproval)
        {
            _agenda = agenda ?? new List<string>();
            _attendees = attendees ?? new List<Person>();
        }

        public override List<Person> GetParticipants()
        {
            return _attendees;
        }

        public override void SendNotifications()
        {
            base.SendNotifications();

            if (_agenda.Count > 0)
            {
                Console.WriteLine($"[{Title}] Рассылка повестки дня:");
                foreach (var item in _agenda)
                {
                    Console.WriteLine($"  - {item}");
                }
            }
            else
            {
                Console.WriteLine($"[{Title}] Повестка дня пуста.");
            }
        }

        public new bool Cancel(string reason)
        {
            bool cancelled = base.Cancel(reason);

            if (cancelled)
            {
                Console.WriteLine($"[{Title}] Уведомление участникам ({_attendees.Count} чел.):");
                foreach (var person in _attendees)
                {
                    Console.WriteLine($"  -> {person.FirstName} {person.LastName}, встреча отменена. Причина: {reason}");
                }
            }

            return cancelled;
        }
    }
}