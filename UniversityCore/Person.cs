using System;
using System.Collections.Generic;

namespace UniversityCore
{
    public class Person
    {
        protected string _firstName;
        protected string _lastName;
        protected string _email;
        protected DateTime _dateOfBirth;
        private static int _personCounter;

        public string FirstName => _firstName;
        public string LastName => _lastName;
        public string Email => _email;
        public int Id { get; }

        public Person(string firstName, string lastName, string email, DateTime dateOfBirth)
        {
            _firstName = firstName;
            _lastName = lastName;
            _email = email;
            _dateOfBirth = dateOfBirth;
            Id = ++_personCounter;
        }

        public virtual int GetAccessLevel()
        {
            return 0;
        }

        public virtual List<string> PerformDailyTasks()
        {
            return new List<string> { "Check notifications" };
        }

        public virtual string GenerateReport()
        {
            return $"{_firstName} {_lastName}, ID: {Id}";
        }

        public virtual string GetDashboardUrl()
        {
            return "/dashboard";
        }

        public string GetUniqueIdentifier()
        {
            return $"{GetType().Name}-{Id}";
        }

        public virtual string GetPersonInfo()
        {
            return $"Имя: {_firstName} {_lastName}\nEmail: {_email}\nДата рождения: {_dateOfBirth:yyyy-MM-dd}\n";
        }

        public override string ToString()
        {
            return $"{_firstName} {_lastName} ({GetType().Name})";
        }
    }
}