using System;
using System.Collections.Generic;
using System.Linq;
using UniversityCore.Models.Students;
using UniversityCore.Models.AcademicStaff; 

namespace UniversityCore.Models.Activities
{
    public class AcademicActivity : UniversityActivity
    {
        protected string _courseCode;
        protected Instructor _instructor;
        protected Course _course; 

        public AcademicActivity(string title, Course course, Instructor instructor)
            : base(title)
        {
            _course = course;
            _courseCode = course.CourseCode;
            _instructor = instructor;
        }

        public override string GetActivityInfo()
        {
            string baseInfo = base.GetActivityInfo();
            string instructorName = _instructor != null ? $"{_instructor.FirstName} {_instructor.LastName}" : "не назначен";

            return baseInfo + $"\nКурс: {_courseCode} | Инструктор: {instructorName}";
        }

        public override List<Person> GetParticipants()
        {
            var participants = new List<Person>();

            if (_course != null)
            {
                participants.AddRange(_course.Students);
            }

            if (_instructor != null)
            {
                participants.Add(_instructor);
            }

            return participants;
        }

        public virtual List<string> GetAcademicRequirements()
        {
            return new List<string>
            {
                "Соблюдение академической этики",
                "Посещение согласно расписанию"
            };
        }
    }
}