using System;
using System.Collections.Generic;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Courses
{
    public class AdvancedLectureCourse : LectureCourse
    {
        private List<string> _researchProjects = new();

        public AdvancedLectureCourse(string courseCode, string title, int credits, int semester, int maxStudents,
                                     int lectureHours, int recitationHours)
            : base(courseCode, title, credits, semester, maxStudents, lectureHours, recitationHours)
        {
        }

        public void AddResearchProject(string projectName)
        {
            _researchProjects.Add(projectName);
        }

        public override string GetCourseInfo()
        {
            string baseInfo = base.GetCourseInfo();
            return baseInfo + $"\nИсследовательских проектов: {_researchProjects.Count}";
        }

        public override Grade CalculateFinalGrade(Student student, bool includeCurve)
        {
            var grade = base.CalculateFinalGrade(student, includeCurve);

            double projectBonus = _researchProjects.Count * 5.0;

            if (projectBonus > 0)
            {
                var rubrics = new Dictionary<string, double>
                {
                    { "Lectures", 0.7 * 100.0 + projectBonus },
                    { "Practice", HasRecitation ? 0.3 * 100.0 + projectBonus : 0.0 }
                };

                foreach (var key in new List<string>(rubrics.Keys))
                {
                    rubrics[key] = Math.Min(100, rubrics[key]);
                }

                Console.WriteLine($"[AdvancedLectureCourse] Учтены исследовательские проекты (+{projectBonus} баллов)");
                return new Grade(GradeType.Homework, rubrics);
            }

            return grade;
        }
    }
}