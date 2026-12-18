using System;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Courses
{
    public class GradingSystem
    {
        public void ProcessCourse(Course course, Student student)
        {
            // ВАЖНО: переменная имеет тип Course.
            // Метод CalculateFinalGrade(Student) в Course объявлен как virtual.
            // Но в LectureCourse он СКРЫТ через new.
            // Поскольку тип переменной — Course, а наследник не переопределял этот метод,
            // вызовется БАЗОВАЯ версия Course.CalculateFinalGrade.
            Console.WriteLine("[ProcessCourse] Вызов через тип Course:");
            var grade = course.CalculateFinalGrade(student);
            Console.WriteLine($"Результат: {grade.CalculateLetterGrade()}");
        }

        public void ProcessLectureCourse(LectureCourse course, Student student)
        {
            // ВАЖНО: переменная имеет тип LectureCourse.
            // Метод CalculateFinalGrade(Student) в LectureCourse скрыт через new.
            // Компилятор ищет метод по статическому типу переменной (LectureCourse)
            // и находит скрытую версию.
            Console.WriteLine("[ProcessLectureCourse] Вызов через тип LectureCourse:");
            var grade = course.CalculateFinalGrade(student);
            Console.WriteLine($"Результат: {grade.CalculateLetterGrade()}");
        }

        public void TestPolymorphism(Student student)
        {
            Console.WriteLine("=== Тест полиморфизма: CalculateFinalGrade ===");

            var advCourse = new AdvancedLectureCourse("CS101", "Программирование", 5, 1, 30, 40, 20);
            advCourse.AddResearchProject("AI Project");

            Course cRef = advCourse;
            LectureCourse lcRef = advCourse;
            AdvancedLectureCourse advRef = advCourse;

            Console.WriteLine("\n1. Вызов через переменную типа Course:");
            // Вызовется версия Course (virtual/override), 
            // так как new в LectureCourse прервал цепочку виртуальности.
            cRef.CalculateFinalGrade(student);

            Console.WriteLine("\n2. Вызов через переменную типа LectureCourse:");
            // Вызовется версия LectureCourse (скрытая через new).
            lcRef.CalculateFinalGrade(student);

            Console.WriteLine("\n3. Вызов через переменную типа AdvancedLectureCourse:");
            // В AdvancedLectureCourse нет своей версии (Student), поэтому
            // вызовется унаследованная версия LectureCourse (скрытая через new).
            advRef.CalculateFinalGrade(student);

            Console.WriteLine("\n4. Вызов версии с bool через переменную типа LectureCourse:");
            // Вызовется версия LectureCourse (new virtual), 
            // так как в AdvancedLectureCourse она не переопределена.
            lcRef.CalculateFinalGrade(student, true);

            Console.WriteLine("\n5. Вызов версии с bool через переменную типа AdvancedLectureCourse:");
            // Вызовется версия AdvancedLectureCourse (override).
            advRef.CalculateFinalGrade(student, true);
        }

        /*
        ТАБЛИЦА ВЫЗОВОВ ДЛЯ AdvancedLectureCourse:

        | Тип переменной        | Метод                              | Вызванная версия                     |
        |-----------------------|------------------------------------|--------------------------------------|
        | Course                | CalculateFinalGrade(student)       | Course (virtual/override)            |
        | LectureCourse         | CalculateFinalGrade(student)       | LectureCourse (new)                  |
        | AdvancedLectureCourse | CalculateFinalGrade(student)       | LectureCourse (new, унаследован)     |
        | LectureCourse         | CalculateFinalGrade(student, true) | LectureCourse (new virtual)          |
        | AdvancedLectureCourse | CalculateFinalGrade(student, true) | AdvancedLectureCourse (override)     |
        */
    }
}