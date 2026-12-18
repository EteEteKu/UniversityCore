using System;
using System.Collections.Generic;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Finances
{
    public class MeritScholarship : Scholarship
    {
        private double _minimumGPA;
        private List<string> _requiredAchievements;

        public MeritScholarship(decimal amount, string relatedPersonId, string scholarshipName, string source, List<string> requirements, Student student, double minimumGPA, List<string> requiredAchievements)
            : base(amount, relatedPersonId, scholarshipName, source, requirements, student)
        {
            _minimumGPA = minimumGPA;
            _requiredAchievements = requiredAchievements ?? new List<string>();
        }

        public override bool CheckEligibility(Student student)
        {
            if (!base.CheckEligibility(student))
                return false;


            if (student.GetTranscript().GPA < _minimumGPA)
            {
                Console.WriteLine($"Ошибка: GPA студента ({student.GetTranscript().GPA:F2}) ниже минимального ({_minimumGPA:F2}).");
                return false;
            }

            return true;
        }

        public bool EvaluatePerformance(Student student)
        {
            if (student == null)
            {
                Console.WriteLine("Студент не указан.");
                return false;
            }

            double currentGPA = student.GetTranscript().GPA;
            bool meetsRequirement = currentGPA >= _minimumGPA;

            Console.WriteLine($"[MeritScholarship] Отчет для студента {student.FirstName} {student.LastName}:");
            Console.WriteLine($"Текущий GPA: {currentGPA}");
            Console.WriteLine($"Минимальный GPA: {_minimumGPA}");
            Console.WriteLine($"Соответствует требованиям: {(meetsRequirement ? "Да" : "Нет")}");

            if (_requiredAchievements.Count > 0)
            {
                Console.WriteLine($"Необходимые достижения: {string.Join(", ", _requiredAchievements)}");
            }

            return meetsRequirement;
        }
    }
}