using System;
using System.Collections.Generic;
using System.Linq;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Activities
{
    public class SocialActivity : UniversityActivity
    {
        protected Student _organizer;
        protected int _maxParticipants;
        protected List<Student> _participants;

        public SocialActivity(string title, Student organizer, int maxParticipants)
            : base(title)
        {
            _organizer = organizer;
            _maxParticipants = maxParticipants;
            _participants = new List<Student>();
        }

        public override List<Person> GetParticipants()
        {
            var persons = new List<Person>();

            foreach (var student in _participants)
            {
                persons.Add(student);
            }

            return persons;
        }

        public override bool Schedule(DateTime when, Classroom where)
        {
            if (_maxParticipants <= 0)
            {
                Console.WriteLine($"[{Title}] ошибка!! лими участников и тыры пыры");
                return false;
            }

            return base.Schedule(when, where);
        }

        public bool AddParticipant(Student student)
        {
            if (student == null) return false;

            if (_participants.Count >= _maxParticipants)
            {
                Console.WriteLine($"[{Title}] Не удалось добавить {student.FirstName}: достигнут лимит в {_maxParticipants} чел");
                return false;
            }

            if (_participants.Contains(student))
            {
                Console.WriteLine($"[{Title}] {student.FirstName} уже участвует в мероприятии.");
                return false;
            }

            _participants.Add(student);
            Console.WriteLine($"[{Title}] {student.FirstName} {student.LastName} добавлен(а) в список участников.");
            return true;
        }
    }
}