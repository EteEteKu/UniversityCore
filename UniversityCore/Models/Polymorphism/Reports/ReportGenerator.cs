using System;
using System.IO;

namespace UniversityCore.Models.Polymorphism.Reports
{
    public class ReportGenerator
    {
        public virtual string GenerateReport()
        {
            return "Базовый отчёт";
        }

        public virtual void ExportToPDF(string path)
        {
            Console.WriteLine($"[ReportGenerator] Экспорт отчёта в PDF: {path}");
        }
        

        public virtual string GetReportTitle()
        {
            return "Отчёт";
        }

        public void SaveReport()
        {
            string path = "report.txt";
            File.WriteAllText(path, GenerateReport());
            Console.WriteLine($"[ReportGenerator] Отчёт сохранён: {Path.GetFullPath(path)}");
        }
    }
}