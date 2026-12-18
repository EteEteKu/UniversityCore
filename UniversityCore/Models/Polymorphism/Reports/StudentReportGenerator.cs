using System;
using System.IO;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Polymorphism.Reports
{
    public class StudentReportGenerator : ReportGenerator
    {
        protected Student _student;

        public StudentReportGenerator(Student student)
        {
            _student = student;
        }

        public override string GenerateReport()
        {
            string baseReport = base.GenerateReport();
            return baseReport + "\n" + GetGPASection();
        }

        public new virtual void ExportToPDF(string path)
        {
            Console.WriteLine($"Экспорт студенческого отчёта в PDF: {path}");
            Console.WriteLine($" Колонтитул: Студент {_student.FirstName} {_student.LastName}, id={_student.StudentId}");
        }

        public virtual void ExportToPDF(string path, bool includeDetails)
        {
            ExportToPDF(path);
        }

        public new void SaveReport()
        {
            string path = "student_report.txt";
            File.WriteAllText(path, GenerateReport());
            Console.WriteLine($" Отчёт сохранён: {Path.GetFullPath(path)}");
            Console.WriteLine($" Портфолио студента {_student.StudentId} обновлено.");
        }

        public virtual string GetGPASection()
        {
            var transcript = _student.GetTranscript();
            double gpa = transcript?.GPA ?? 0.0;
            return $"GPA\nGPA студента: {gpa}";
        }
    }
}