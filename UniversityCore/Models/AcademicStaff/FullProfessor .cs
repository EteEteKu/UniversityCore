using System;
using System.Collections.Generic;
using UniversityCore.Models.Students;
using UniversityCore.Models.Polymorphism.Assignments;

namespace UniversityCore.Models.AcademicStaff
{
    public class FullProfessor : Instructor
    {
        private const decimal BASERATE = 100000m;

        public FullProfessor(string firstName, string lastName, string email, DateTime dateOfBirth,
            string department, DateTime hireDate, string rank)
            : base(firstName, lastName, email, dateOfBirth, department, hireDate, rank)
        {
        }

        public override decimal CalculateSalary(decimal? bR = null)
        {
            decimal total = base.CalculateSalary(BASERATE);
            if (_graduateStudents.Count > 0)
            {
                total += AdvisedStudents.Count * 1000;
            }
            return total;
        }

        public override int GetMaxTeachingLoad() => 5;

        public override bool CanSuperviseGradStudent(Student student = null)
        {
            return student != null;
        }

        public override int GetAccessLevel()
        {
            return 4;
        }

        public override List<string> PerformDailyTasks()
        {
            var baseDaily = base.PerformDailyTasks();
            baseDaily.Add("Manage research group");
            baseDaily.Add("Review dissertations");
            return baseDaily;
        }

        public override bool GradeAssignment(Assignment assignment, Student student, Grade grade)
        {
            if (_courses.Count > 3)
            {
                Console.WriteLine("Более 3 курсов — делегирую оценивание ассистентам");
            }
            return base.GradeAssignment(assignment, student, grade);
        }

        public sealed override List<string> PrepareLecture(Course course)
        {
            var materials = base.PrepareLecture(course);
            materials.Add("Научные статьи по теме");
            materials.Add("Данные исследовательских проектов");
            return materials;
        }

        public virtual List<string> ManageResearchGroup()
        {
            return new List<string>
            {
                "Провести встречу группы",
                "Проверить прогресс аспирантов",
                "Подготовить грантовую заявку"
            };
        }


    }
}