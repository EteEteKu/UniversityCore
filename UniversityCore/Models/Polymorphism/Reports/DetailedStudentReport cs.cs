using System;
using System.Collections.Generic;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Polymorphism.Reports
{
    public class DetailedStudentReport : StudentReportGenerator
    {
        public DetailedStudentReport(Student student) : base(student) { }

        public override string GenerateReport()
        {
            string baseReport = base.GenerateReport();

            var sb = $"{baseReport}\n=== Детали по курсам ===\n";

            foreach (var course in _student.CurrentCourses)
            {
                double courseGpa = _student.GetTranscript().GetCourseGPA(course.CourseCode);
                sb += $"\n  • {course.CourseCode} — {course.Title}: GPA = {courseGpa}";
            }

            return sb.ToString();
        }

        public override string GetGPASection()
        {
            string baseSection = base.GetGPASection();

            double gpa = _student.GetTranscript()?.GPA ?? 0.0;
            int bars = (int)Math.Round(gpa * 10);

            return baseSection + $"\nДинамика GPA: [ЪЪЪЪ] {gpa}";
        }
        
        public new void ExportToPDF(string path, bool includeDetails)
        {
            Console.WriteLine($"[DetailedStudentReport] Экспорт в PDF: {path}");
            Console.WriteLine($"[DetailedStudentReport] Включить детали: {includeDetails}");

            if (includeDetails)
            {
                Console.WriteLine("[DetailedStudentReport] Добавлены секции по каждому курсу и график GPA.");
            }
        }
    }

}