using System;
using System.Collections.Generic;
using System.Linq;

namespace UniversityCore
{
    public class CourseStatistics
    {
        public int TotalCourses { get; }
        public double AverageEnrollment { get; }
        public int FullCoursesCount { get; }

        public CourseStatistics(int totalCourses, double averageEnrollment, int fullCoursesCount)
        {
            TotalCourses = totalCourses;
            AverageEnrollment = averageEnrollment;
            FullCoursesCount = fullCoursesCount;
        }

        public override string ToString() =>
            $"Courses: {TotalCourses}, Avg enrollment: {AverageEnrollment:F2}, Full: {FullCoursesCount}";
    }

    public delegate void LoggerHandler(string message);

    public class Logger
    {
        public static void LogToConsoleMessage(string message)
        {
            Console.WriteLine(message);
        }
    }

    public class Department
    {
        private const int MAX_COURSES_PER_DEPARTMENT = 50;

        private readonly Dictionary<string, Course> _courses = new();
        private double _budget;

        public event LoggerHandler? OnLog;

        public Department(string name = "Default")
        {
            Name = name;
            OnLog += Logger.LogToConsoleMessage;
        }

        public string Name { get; }

        public IReadOnlyDictionary<string, Course> Courses => _courses;

        public double Budget
        {
            get => _budget;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Бюджет не может быть отрицательным");

                OnLog?.Invoke($"Budget changed: {_budget} to {value}");
                _budget = value;
            }
        }

        public bool AddCourse(Course course)
        {
            _courses[course.CourseCode] = course;
            return true;
        }

        public bool RemoveCourse(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return false;
            return _courses.Remove(code);
        }

        public Course? GetCourseByCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return null;
            return _courses.TryGetValue(code, out var c) ? c : null;
        }

        public CourseStatistics GetCourseStatistics()
        {
            int total = _courses.Count;
            if (total == 0)
                return new CourseStatistics(0, 0, 0);

            double avg = _courses.Values.Average(c => c.EnrolledCount);
            int full = _courses.Values.Count(c => !c.IsAvailable);
            return new CourseStatistics(total, avg, full);
        }

        public static List<Department> CreateDefaultDepartments()
        {
            return new List<Department>
            {
                new Department("Кафедра информатики"),
                new Department("Кафедра математики"),
                new Department("Кафедра физики"),
            };
        }
    }
}