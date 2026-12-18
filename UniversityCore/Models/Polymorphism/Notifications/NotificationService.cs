using System;
using System.Collections.Generic;
using UniversityCore.Models.AcademicStaff;
using UniversityCore.Models.Polymorphism.Assignments;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Polymorphism.Notifications
{
    public class NotificationService
    {
        public void Notify(Person person, string message)
        {
            Console.WriteLine(FormatMessage(person, message));
        }

        public void Notify(Student student, Assignment assignment)
        {

            var span = assignment.Deadline - DateTime.Now;
            string tail = assignment.IsOverdue ? "СРОК ИСТЁК" : $"осталось {span.Days} дн. {span.Hours} ч.";

            string msg = $"Напоминание: '{assignment.Title}' (курс {assignment.CourseCode}), {tail}";
            Console.WriteLine(FormatMessage(student, msg));
        }

        public void Notify(Instructor instructor, List<Assignment> submissions)
        {

            int count = submissions?.Count ?? 0;
            string msg = $"Сводка: получено работ на проверку — {count}";
            Console.WriteLine(FormatMessage(instructor, msg));

            if (submissions != null)
            {
                foreach (var a in submissions)
                {
                    Console.WriteLine($"   • {a.Title} (id={a.AssignmentId})");
                }
            }
        }

        public void Notify(List<Person> recipients, string message)
        {

            foreach (var p in recipients)
            {
                if (p != null)
                    Console.WriteLine(FormatMessage(p, message));
            }
        }

        public void Notify(Course course, string message)
        {

            foreach (var p in course.Students)
            {
                if (p is Student s)
                    Console.WriteLine(FormatMessage(s, message));
            }
        }

        private string FormatMessage(Person recipient, string message)
        {
            string name = $"{recipient.FirstName} {recipient.LastName}";
            return $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] -> {name}: {message}";
        }
    }
}