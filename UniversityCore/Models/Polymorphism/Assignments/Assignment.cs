using System;
using System.Collections.Generic;

namespace UniversityCore.Models.Polymorphism.Assignments
{
    public enum AssignmentType
    {
        Homework,
        Project,
        Quiz,
        Essay,
        Lab
    }

    public class Assignment
    {
        public string AssignmentId { get; set; }
        public string Title { get; set; }
        public DateTime Deadline { get; set; }
        public int MaxScore { get; set; }
        public string CourseCode { get; set; }
        public AssignmentType Type { get; set; }

        public List<string> Attachments { get; set; } = new List<string>();

        public bool IsOverdue => DateTime.Now > Deadline;

        public Assignment() { }

        public Assignment(string assignmentId, string title, DateTime deadline,
                      int maxScore, string courseCode, AssignmentType type)
        {
            AssignmentId = assignmentId;
            Title = title;
            Deadline = deadline;
            MaxScore = maxScore;
            CourseCode = courseCode;
            Type = type;
        }

        public override string ToString()
        {
            return $"[{Type}] {Title} (id={AssignmentId}, course={CourseCode}, " +
                   $"deadline={Deadline:yyyy-MM-dd HH:mm}, max={MaxScore}, " +
                   $"{(IsOverdue ? "ПРОСРОЧЕНО" : "активно")})";
        }
    }
}