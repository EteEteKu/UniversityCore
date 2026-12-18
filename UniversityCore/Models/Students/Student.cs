using System;
using System.Collections.Generic;
using System.Linq;
using UniversityCore.Models.Polymorphism.Assignments;

namespace UniversityCore.Models.Students
{
    public class Student : Person
    {
        protected int _enrollmentYear;
        protected string _major;
        protected string _studentType;
        private static int _studentCounter;
        private List<Course> _currentCourses = new List<Course>();
        protected Transcript _transcript;
        protected readonly List<string> _clubs = new List<string>();

        public AssignmentManager Assignments { get; set; }

        public int StudentId { get; }
        public IReadOnlyList<Course> CurrentCourses => _currentCourses;
        public IReadOnlyList<string> Clubs => _clubs;

        public Student(string firstName, string lastName, string email, DateTime dateOfBirth,
            int enrollmentYear, string major, string studentType)
            : base(firstName, lastName, email, dateOfBirth)
        {
            _enrollmentYear = enrollmentYear;
            _major = major;
            _studentType = studentType;
            StudentId = ++_studentCounter;
            _transcript = new Transcript(StudentId);
        }

        public Transcript GetTranscript() => _transcript;

        public List<Assignment> FindAssignments(Student student)
        {
            if (student is null || student.Assignments is null)
                return new List<Assignment>();

            return student.Assignments
                         .GetAssignmentsByCourse()
                         .SelectMany(kv => kv.Value)
                         .ToList();
        }

        public List<Assignment> FindAssignments(Course course)
        {
            if (course is null || Assignments is null)
                return new List<Assignment>();

            var dict = Assignments.GetAssignmentsByCourse();
            return dict.TryGetValue(course.CourseCode, out var list)
                ? new List<Assignment>(list)
                : new List<Assignment>();
        }

        public List<Assignment> FindAssignments(DateTime deadline)
        {
            if (Assignments is null) return new List<Assignment>();

            return Assignments
                .GetAssignmentsByCourse()
                .SelectMany(kv => kv.Value)
                .Where(a => a.Deadline.Date == deadline.Date)
                .ToList();
        }

        public List<Assignment> FindAssignments(AssignmentType type)
        {
            if (Assignments is null) return new List<Assignment>();

            return Assignments
                .GetAssignmentsByCourse()
                .SelectMany(kv => kv.Value)
                .Where(a => a.Type == type)
                .ToList();
        }


        public List<Assignment> FindAssignments(Student student, Course course)
        {
            if (student is null || course is null || student.Assignments is null)
                return new List<Assignment>();

            var dict = student.Assignments.GetAssignmentsByCourse();
            return dict.TryGetValue(course.CourseCode, out var list)
                ? new List<Assignment>(list)
                : new List<Assignment>();
        }

        public virtual decimal CalculateTuition()
        {
            if (_studentType == "Budget") return 0m;
            return _studentType switch
            {
                "Bachelor" => 120_000m,
                "Master" => 150_000m,
                "PhD" => 0m,
                _ => 100_000m
            };
        }

        public virtual int GetMaxCourseLoad()
        {
            return _studentType switch
            {
                "Bachelor" => 15,
                "Master" => 10,
                "PhD" => 7,
                _ => 5
            };
        }

        private bool CanEnrollInCourse(Course course)
        {
            if (course is null) return false;
            if (!course.IsAvailable) return false;
            if (_currentCourses.Count >= GetMaxCourseLoad()) return false;
            return true;
        }

        public bool RegisterForCourse(Course course)
        {
            if (CanEnrollInCourse(course))
            {
                _currentCourses.Add(course);
                return true;
            }
            return false;
        }

        public override string GetPersonInfo()
        {
            string baseInfo = base.GetPersonInfo();
            baseInfo += $"student id: {StudentId}\n" +
                $"enrollment year: {_enrollmentYear}\n" +
                $"major: {_major}\n" +
                $"student type: {_studentType}\n";
            return baseInfo;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | {StudentId}, {_major}, {_studentType}, {_enrollmentYear}, курсов: {_currentCourses.Count}";
        }

        public override int GetAccessLevel()
        {
            base.GetAccessLevel();
            return 1;
        }

        public override List<string> PerformDailyTasks()
        {
            var curDaily = base.PerformDailyTasks();
            curDaily.Add("Check assignments");
            curDaily.Add("Attend classes");
            return curDaily;
        }

        public sealed override string GetDashboardUrl()
        {
            return "/student/dashboard";
        }

        public virtual bool SubmitAssignment(string courseCode, Assignment assignment)
        {
            return false;
        }

        public virtual Transcript ViewGrades()
        {
            return new Transcript(StudentId);
        }
    }
}