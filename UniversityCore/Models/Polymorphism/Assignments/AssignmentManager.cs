using System;
using System.Collections.Generic;
using System.Linq;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Polymorphism.Assignments
{
    public class AssignmentManager
    {
        private Dictionary<string, List<Assignment>> _assignmentsByCourse = new();
        private static int _idCounter = 1;

        public Assignment CreateAssignment(string title)
        {
            return CreateAssignment(title, DateTime.Now.AddDays(7), 100);
        }

        public Assignment CreateAssignment(string title, DateTime deadline)
        {
            return CreateAssignment(title, deadline, 100);
        }

        public Assignment CreateAssignment(string title, DateTime deadline, int maxScore)
        {
            return CreateAssignment(title, deadline, maxScore, AssignmentType.Homework);
        }

        public Assignment CreateAssignment(string title, DateTime deadline, int maxScore, AssignmentType type)
        {
            return CreateAssignment(title, deadline, maxScore, type, new List<string>());
        }

        public Assignment CreateAssignment(string title, DateTime deadline, int maxScore, AssignmentType type, List<string> attachments)
        {
            var assignment = new Assignment
            {
                AssignmentId = $"A{_idCounter++}",
                Title = title,
                Deadline = deadline,
                MaxScore = maxScore,
                Type = type,
                CourseCode = "DEFAULT",
                Attachments = attachments ?? new List<string>()
            };

            if (!_assignmentsByCourse.ContainsKey(assignment.CourseCode))
            {
                _assignmentsByCourse[assignment.CourseCode] = new List<Assignment>();
            }
            _assignmentsByCourse[assignment.CourseCode].Add(assignment);

            return assignment;
        }

        internal Dictionary<string, List<Assignment>> GetAssignmentsByCourse()
        {
            return _assignmentsByCourse;
        }

        private Dictionary<string, List<string>> _submissions = new();

        public bool SubmitAssignment(Student student, string assignmentId)
        {
            Assignment assignment = null;
            foreach (var list in _assignmentsByCourse.Values)
            {
                assignment = list.Find(a => a.AssignmentId == assignmentId);
                if (assignment != null) break;
            }

            if (assignment == null) return false;
            return SubmitAssignment(student, assignment);
        }

        public bool SubmitAssignment(Student student, Assignment assignment)
        {
            return SubmitAssignment(student, assignment, new List<string>());
        }

        public bool SubmitAssignment(Student student, Assignment assignment, string file)
        {
            var files = new List<string>();
            if (!string.IsNullOrEmpty(file))
            {
                files.Add(file);
            }
            return SubmitAssignment(student, assignment, files);
        }

        public bool SubmitAssignment(Student student, Assignment assignment, List<string> files)
        {
            return SubmitAssignment(student, assignment, files, "");
        }

        public bool SubmitAssignment(Student student, Assignment assignment, List<string> files, string comments)
        {
            if (student.SubmitAssignment(assignment.CourseCode, assignment))
            {
                _submissions[assignment.AssignmentId] = files ?? new List<string>();
                if (!string.IsNullOrEmpty(comments))
                {
                    _submissions[assignment.AssignmentId].Add($"Comment: {comments}");
                }
                return true;
            }
            return false;
        }

        public virtual Grade GradeAssignment(Assignment assignment, int score)
        {
            return GradeAssignment(assignment, score, "");
        }

        public virtual Grade GradeAssignment(Assignment assignment, int score, string feedback)
        {
            var rubrics = new Dictionary<string, double> { { "Overall", score } };
            var grade = new Grade(GradeType.Homework, rubrics);

            Console.WriteLine($"Оценено задание '{assignment.Title}': {score} ({grade.CalculateLetterGrade()})");
            if (!string.IsNullOrEmpty(feedback))
            {
                Console.WriteLine($"Отзыв: {feedback}");
            }

            return grade;
        }

        public virtual bool GradeAssignment(Assignment assignment, Grade grade)
        {
            if (assignment == null || grade == null) return false;

            Console.WriteLine($"Задание '{assignment.Title}' оценено через Grade: {grade.Score} ({grade.CalculateLetterGrade()})");
            return true;
        }

        public virtual List<Grade> GradeAssignment(List<Assignment> assignments, Dictionary<string, int> scores)
        {
            var grades = new List<Grade>();

            if (assignments == null) return grades;

            foreach (var assignment in assignments)
            {
                if (scores.TryGetValue(assignment.AssignmentId, out int score))
                {
                    var grade = GradeAssignment(assignment, score);
                    grades.Add(grade);
                }
            }

            return grades;
        }
    }
}