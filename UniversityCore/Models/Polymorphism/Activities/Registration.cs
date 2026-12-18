using System;
using System.Collections.Generic;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Activities
{
    public class Registration : AdministrativeActivity
    {
        private DateTime _registrationDeadline;
        private List<Person> _registeredPersons;

        public Registration(string title, string department, bool requiredApproval,
                            DateTime registrationDeadline, List<Person> registeredPersons)
            : base(title, department, requiredApproval)
        {
            _registrationDeadline = registrationDeadline;
            _registeredPersons = registeredPersons ?? new List<Person>();
        }

        public sealed override bool Schedule(DateTime when, Classroom where)
        {
            if (when >= _registrationDeadline)
            {
                Console.WriteLine($"[{Title}] ОШИБКА: Нельзя назначить регистрацию на {when:dd.MM.yyyy HH:mm}.");
                Console.WriteLine($"Дедлайн регистрации истек: {_registrationDeadline:dd.MM.yyyy HH:mm}");
                return false;
            }

            return base.Schedule(when, where);
        }

        public override List<Person> GetParticipants()
        {
            return _registeredPersons;
        }
    }
}