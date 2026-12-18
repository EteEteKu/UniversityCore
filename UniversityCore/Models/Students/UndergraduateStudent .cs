using System;
using System.Collections.Generic;
using UniversityCore.Models.Polymorphism.Assignments;

namespace UniversityCore.Models.Students
{
    public class UndergraduateStudent : Student
    {
        private int _classYear;
        private string _minor;

        public bool EligibleForHonors => _transcript?.GPA >= 3.5;

        public int ClassYear
        {
            get => _classYear;
            set
            {
                if (value > 4 || value < 1)
                {
                    throw new Exception("Значение может быть только от 1 до 4");
                }
                _classYear = value;
            }
        }

        public string Minor
        {
            get => _minor;
            set => _minor = value;
        }

        public UndergraduateStudent(string firstName, string lastName, string email, DateTime dateOfBirth,
            int enrollmentYear, string major, string studentType, int classYear, string minor)
            : base(firstName, lastName, email, dateOfBirth, enrollmentYear, major, studentType)
        {
            ClassYear = classYear;
            Minor = minor;
        }

        public override decimal CalculateTuition()
        {
            return _classYear switch
            {
                1 => 170000m,
                2 => 270000m,
                3 => 370000m,
                4 => 470000m,
                _ => 0m
            };
        }

        public override int GetMaxCourseLoad()
        {
            return 6;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | доп специальность: {_minor} | год обучения: {_classYear}";
        }

        public override List<string> PerformDailyTasks()
        {
            var curDaily = base.PerformDailyTasks();
            curDaily.Add("Participate in extracurricular activities");
            return curDaily;
        }

        public override bool SubmitAssignment(string courseCode, Assignment assignment)
        {
            if (assignment.IsOverdue)
            {
                Console.WriteLine($"Ээ работа просрочена, {assignment.ToString()}");
            }
            return base.SubmitAssignment(courseCode, assignment);
        }

        public virtual void ParticipateInClub(string clubName)
        {
            if (_clubs.Contains(clubName))
            {
                Console.WriteLine($"Студент уже состоит в клубе: {clubName}");
                return;
            }

            _clubs.Add(clubName);
            Console.WriteLine($"Студент {FirstName} {LastName} вступил в клуб: {clubName}");
        }
    }
}