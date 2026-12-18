using System;
using System.Collections.Generic;
using UniversityCore.Models.AcademicStaff;
using UniversityCore.Models.Polymorphism.Assignments;
using UniversityCore.Models.Staff;
using UniversityCore.Models.Students;

namespace UniversityCore.Demo
{
    public class Demo_1_3_2
    {
        public static void ProcessPerson(Person person)
        {
            if (person is null) return;

            Console.WriteLine($"--- ProcessPerson: {person.GetType().Name} ---");

            if (person is Student s)
            {
                Console.WriteLine($"Студент: {s.FirstName} {s.LastName}, id={s.StudentId}");
                Console.WriteLine($"Курсов: {s.CurrentCourses.Count}, клубов: {s.Clubs.Count}");
            }
            else if (person is Instructor i)
            {
                Console.WriteLine($"Преподаватель: {i.FirstName} {i.LastName}");
            }
            else if (person is Staff st)
            {
                Console.WriteLine($"Сотрудник: {st.FirstName} {st.LastName}");
            }
            else
            {
                Console.WriteLine($"Просто Person: {person.FirstName} {person.LastName}");
            }

            var tasks = person.PerformDailyTasks();
            Console.WriteLine("Задачи:");
            foreach (var t in tasks)
                Console.WriteLine($"  • {t}");
        }

        public static void ProcessMultiple(Person[] persons)
        {
            if (persons is null) return;

            foreach (var p in persons)
            {
                if (p is null) continue;

                Console.WriteLine($"=== {p.GetType().Name} ===");
                Console.WriteLine($"AccessLevel: {p.GetAccessLevel()}");
                Console.WriteLine("PerformDailyTasks:");
                foreach (var t in p.PerformDailyTasks())
                    Console.WriteLine($"  • {t}");
                Console.WriteLine("GenerateReport:");
                Console.WriteLine(p.GenerateReport());
                Console.WriteLine();
            }
        }

        public static void Run()
        {
            var manager = new AssignmentManager();
            var advanced = new AdvancedAssignmentManager();

            Console.WriteLine("=== CreateAssignment ===");
            var a1 = manager.CreateAssignment("ДЗ по алгоритмам");
            var a2 = manager.CreateAssignment("Курсовая", DateTime.Now.AddDays(14));
            var a3 = manager.CreateAssignment("Лаба", DateTime.Now.AddDays(3), 50);
            var a4 = manager.CreateAssignment("Проект", DateTime.Now.AddDays(10), 80, AssignmentType.Project);
            var a5 = manager.CreateAssignment("Эссе", DateTime.Now.AddDays(5), 40, AssignmentType.Essay,
                                              new List<string> { "template.docx" });

            Console.WriteLine(a1);
            Console.WriteLine(a2);
            Console.WriteLine(a3);
            Console.WriteLine(a4);
            Console.WriteLine(a5);

            Console.WriteLine("\n=== GradeAssignment (AssignmentManager) ===");
            manager.GradeAssignment(a1, 85);
            manager.GradeAssignment(a2, 70, "Хорошая работа");
            manager.GradeAssignment(a3, new Grade(GradeType.Homework,
                new Dictionary<string, double> { { "Overall", 45 } }));
            manager.GradeAssignment(new List<Assignment> { a4, a5 },
                new Dictionary<string, int> { { a4.AssignmentId, 75 }, { a5.AssignmentId, 38 } });

            Console.WriteLine("\n=== GradeAssignment (AdvancedAssignmentManager) ===");
            advanced.GradeAssignment(a1, 85);
            advanced.GradeAssignment(a2, 70, "Хорошая работа");
            advanced.GradeAssignment(new List<Assignment> { a4, a5 },
                new Dictionary<string, int> { { a4.AssignmentId, 75 }, { a5.AssignmentId, 38 } });
            advanced.GradeAssignment(a1, 0, "по рубрикам",
                new Dictionary<string, int> { { "Структура", 25 }, { "Содержание", 30 }, { "Оформление", 15 } });
            advanced.GradeAssignment(a2, 120, "авто-проверка", true);

            Console.WriteLine("\n=== Полиморфизм через базовый тип ===");
            AssignmentManager poly = new AdvancedAssignmentManager();
            poly.GradeAssignment(a3, 60);
            poly.GradeAssignment(a3, 60, "через базовый тип");
            poly.GradeAssignment(new List<Assignment> { a3 },
                new Dictionary<string, int> { { a3.AssignmentId, 60 } });

            Console.WriteLine("\n=== ProcessPerson ===");
            var student = new UndergraduateStudent("Иван", "Петров", "i@e.ru",
                new DateTime(2004, 5, 1), 2022, "CS", "Bachelor", 2, "Math");
            var course = new Course("CS101", "Программирование", 5, 1, 30);
            course.EnrollStudent(student);
            student.RegisterForCourse(course);
            student.ParticipateInClub("Робототехника");

            ProcessPerson(student);

            Console.WriteLine("\n=== ProcessMultiple ===");
            var person2 = new Person("Мария", "Иванова", "m@e.ru", new DateTime(2005, 1, 1));
            ProcessMultiple(new Person[] { student, person2 });


            


        }
    }
}