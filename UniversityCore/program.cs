using System;
using System.Collections.Generic;
using UniversityCore.Demo;
using UniversityCore.Models.AcademicStaff;
using UniversityCore.Models.Staff;
using UniversityCore.Models.Students;

namespace UniversityCore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var persons = new List<Person>
            {
                new UndergraduateStudent("Иван", "Иванов", "ivan@mail.ru", new DateTime(2005, 3, 12), 2023, "CS", "Bachelor", 1, "Math"),
                new GraduateStudent("Пётр", "Петров", "petr@mail.ru", new DateTime(2001, 7, 8), 2022, "CS", "Master", "Graphs", "Computer Science"),
                new PhDStudent("Анна", "Сидорова", "anna@mail.ru", new DateTime(1998, 1, 20), 2021, "CS", "PhD", 1, "AI", "Neural Nets", "Machine Learning"),
                new AssistantProfessor("Олег", "Козлов", "oleg@mail.ru", new DateTime(1985, 5, 5), "CS", new DateTime(2020, 9, 1), "JUNIOR"),
                new FullProfessor("Мария", "Смирнова", "maria@mail.ru", new DateTime(1970, 11, 11), "CS", new DateTime(2000, 9, 1), "SENIOR"),
                new Administrator("Сергей", "Волков", "sergey@mail.ru", new DateTime(1980, 2, 2), "Manager", "101")
            };

            foreach (Person p in persons)
            {
                Console.WriteLine(p.PerformDailyTasks());
                Console.WriteLine(p.GetAccessLevel());
                Console.WriteLine(p.GenerateReport());
                Console.WriteLine();
            }

            var us = new UndergraduateStudent("Иван", "Иванов", "ivan@mail.ru", new DateTime(2005, 3, 12), 2023, "CS", "Bachelor", 1, "Math");
            foreach (string task in us.PerformDailyTasks())
            {
                Console.WriteLine(task);
            }

            Person p1 = new UndergraduateStudent("Иван", "Иванов", "ivan@mail.ru", new DateTime(2005, 3, 12), 2023, "CS", "Bachelor", 1, "Math");
            Person p2 = new Instructor("Олег", "Козлов", "oleg@mail.ru", new DateTime(1985, 5, 5), "CS", new DateTime(2020, 9, 1), "JUNIOR");

            Console.WriteLine(p1.GetUniqueIdentifier());
            Console.WriteLine(p2.GetUniqueIdentifier());
            Console.WriteLine(p1 is Instructor i ? i.AccessAdminPanel() : "нет доступа");
            Console.WriteLine(p2 is Instructor i2 ? i2.AccessAdminPanel() : "нет доступа");

            Console.WriteLine("\n========== ДЕМО 1.3.2 ==========");
            Demo_1_3_2.Run();

            Console.WriteLine("\n========== ДЕМО 1.3.3 ==========");
            Demo_1_3_3_Reports.Run();
        }
    }
}