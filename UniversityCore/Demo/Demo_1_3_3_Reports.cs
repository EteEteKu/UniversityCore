using System;
using UniversityCore.Models.Students;
using UniversityCore.Models.Polymorphism.Reports;

namespace UniversityCore.Demo
{
    public class Demo_1_3_3_Reports
    {
        public static void Run()
        {
            var student = new UndergraduateStudent("Иван", "Петров", "i@e.ru",
                new DateTime(2004, 5, 1), 2022, "CS", "Bachelor", 2, "Math");

            ReportGenerator baseRef = new DetailedStudentReport(student);
            StudentReportGenerator midRef = new DetailedStudentReport(student);
            DetailedStudentReport actualRef = new DetailedStudentReport(student);

            Console.WriteLine("========== GenerateReport ==========");

            // GenerateReport объявлен virtual в ReportGenerator,
            // переопределён override в StudentReportGenerator,
            // переопределён override в DetailedStudentReport.
            // Цепочка виртуальности НЕ прерывалась, поэтому
            // ВСЕ три вызова попадут в DetailedStudentReport.GenerateReport.
            Console.WriteLine("--- baseRef (тип ReportGenerator) ---");
            Console.WriteLine(baseRef.GenerateReport());

            Console.WriteLine("--- midRef (тип StudentReportGenerator) ---");
            Console.WriteLine(midRef.GenerateReport());

            Console.WriteLine("--- actualRef (тип DetailedStudentReport) ---");
            Console.WriteLine(actualRef.GenerateReport());

            Console.WriteLine();
            Console.WriteLine("========== ExportToPDF ==========");

            // ExportToPDF(string) объявлен virtual в ReportGenerator,
            // НО в StudentReportGenerator он скрыт через new (не override).
            // Цепочка виртуальности ПРЕРВАНА на уровне StudentReportGenerator.
            // Выбор метода идёт по СТАТИЧЕСКОМУ типу переменной:
            //
            // baseRef.ExportToPDF("")   -> ReportGenerator.ExportToPDF
            // midRef.ExportToPDF("")    -> StudentReportGenerator.ExportToPDF (new)
            // actualRef.ExportToPDF("") -> StudentReportGenerator.ExportToPDF (унаследован)
            //
            // В DetailedStudentReport ExportToPDF(string) НЕ переопределён,
            // есть только новая перегрузка ExportToPDF(string, bool).

            Console.WriteLine("--- baseRef (тип ReportGenerator) ---");
            baseRef.ExportToPDF("out.pdf");   // базовая версия ReportGenerator

            Console.WriteLine("--- midRef (тип StudentReportGenerator) ---");
            midRef.ExportToPDF("out.pdf");    // версия StudentReportGenerator (new)

            Console.WriteLine("--- actualRef (тип DetailedStudentReport) ---");
            actualRef.ExportToPDF("out.pdf"); // унаследованная версия StudentReportGenerator (new)
            actualRef.ExportToPDF("out.pdf", true); // новая перегрузка DetailedStudentReport

            Console.WriteLine();
            Console.WriteLine("========== SaveReport ==========");

            // SaveReport() в ReportGenerator НЕВИРТУАЛЬНЫЙ.
            // В StudentReportGenerator скрыт через new.
            // override невозможен (CS0506), поэтому выбор всегда
            // по СТАТИЧЕСКОМУ типу переменной:
            //
            // baseRef.SaveReport()   -> ReportGenerator.SaveReport -> report.txt
            // midRef.SaveReport()    -> StudentReportGenerator.SaveReport -> student_report.txt
            // actualRef.SaveReport() -> StudentReportGenerator.SaveReport (унаследован)

            Console.WriteLine("--- baseRef (тип ReportGenerator) ---");
            baseRef.SaveReport();    // ReportGenerator.SaveReport → report.txt

            Console.WriteLine("--- midRef (тип StudentReportGenerator) ---");
            midRef.SaveReport();     // StudentReportGenerator.SaveReport → student_report.txt

            Console.WriteLine("--- actualRef (тип DetailedStudentReport) ---");
            actualRef.SaveReport();  // унаследованный StudentReportGenerator.SaveReport
        }
    }
}