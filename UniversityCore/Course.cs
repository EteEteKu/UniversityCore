using System;
using System.Collections.Generic;
using System.Linq;
using UniversityCore.Models.Students;

namespace UniversityCore
{
    public delegate void CourseFullEventHandler(string warnedMessage);

    public class Course
    {
        private readonly List<Person> _students = new();
        private int _credits;

        public string CourseCode { get; }
        public string Title { get; set; }
        public int Semester { get; set; }
        public int MaxStudents { get; set; }

        public readonly DateTime CreatedAt = DateTime.Now;

        public event CourseFullEventHandler? CourseFullEvent;

        private readonly Dictionary<string, int> _occupiedByDay = new()
        {
            { "monday", 0 }, { "tuesday", 0 }, { "wednesday", 0 },
            { "thursday", 0 }, { "friday", 0 }, { "saturday", 0 }, { "sunday", 0 }
        };

        public Course(string courseCode, string title, int credits, int semester, int maxStudents)
        {

            CourseCode = courseCode;
            Title = title;
            Credits = credits;
            Semester = semester;
            MaxStudents = maxStudents;
            Console.WriteLine("Course constructor");
        }

        public List<string> Prerequisites { get; set; } = new();

        public int Credits
        {
            get => _credits;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException("Кредиты не могут быть отрицательными");
                _credits = value;
            }
        }

        public Person[] Students => _students.ToArray();
        public int EnrolledCount => _students.Count;

        public bool IsAvailable => _students.Count < MaxStudents;

        public bool EnrollStudent(Person student)
        {

            if (!IsAvailable)
            {
                OnCourseFull();
                return false;
            }
            _students.Add(student);
            return true;
        }

        public bool DropStudent(Person student)
        {
            if (student is null) return false;
            return _students.Remove(student);
        }

        public int GetOccupiedSeatsByDay(string day)
        {
            if (string.IsNullOrWhiteSpace(day))
                throw new ArgumentException("day пустой");
            return _occupiedByDay.TryGetValue(day, out var v) ? v : 0;
        }

        public void SetOccupiedSeatsByDay(string day, int seats)
        {

            _occupiedByDay[day] = seats;
        }

        protected virtual void OnCourseFull() => CourseFullEvent?.Invoke($"Курс {CourseCode} заполнен (max {MaxStudents})");

        public override string ToString()=> $"{CourseCode} — {Title} [{EnrolledCount}/{MaxStudents}]";

        protected void LogCourseActivity(string activity)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {activity}");
        }


        public virtual int CalculateWorkload()
        {
            return Credits * 2;
        }

        public virtual List<string> GetRequiredResources()
        {
            return new List<string>();
        }
        public virtual bool ValidateEnrollment(Student student)
        {

            if (!IsAvailable) return false;


            foreach (string prereqCode in Prerequisites)
            {

                double gpa = student.GetTranscript().GetCourseGPA(prereqCode);

                if (gpa < 2.0)
                {
                    return false;
                }
            }
            return true;
        }
        public virtual string GetCourseInfo()
        {
            return $"{CourseCode} — {Title} [{EnrolledCount}/{MaxStudents}]";
        }

        public virtual Grade CalculateFinalGrade(Student student)
        {
            return new Grade(GradeType.Homework,
                new Dictionary<string, double> { { "Course", 0 } });
        }

        public void PrintSyllabus()
        {
            Console.WriteLine($"[Course] Программа курса {CourseCode} — {Title}");
        }

    }
}