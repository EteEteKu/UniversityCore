using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityCore.Models.AcademicStaff;
using UniversityCore.Models.Polymorphism.Assignments;

namespace UniversityCore.Models.Students
{
    public class GraduateStudent: Student
    {

        private string _thesisTitle;
        private Instructor _advisor;
        private string _researchArea;
        private bool _hasAssistantship;
        private List<string> _publications = new List<string>();
        private int _researchProgress = 0;

        public bool HasAssistantship
        {
            get => _hasAssistantship;
            set => _hasAssistantship = value;
        }

        public GraduateStudent(string firstName, string lastName, string email, DateTime dateOfBirth,
    int enrollmentYear, string major, string studentType, string thesisTitle, string researchArea)
: base(firstName, lastName, email, dateOfBirth, enrollmentYear, major, studentType)
        {
            _thesisTitle = thesisTitle;
            _researchArea = researchArea;
        }

        public void AssignAdvisor(Instructor instructor)
        {
            if (instructor == null)
            {
                Console.WriteLine("Инструктор не задан");
                return;
            }

            if (instructor.CanSuperviseGradStudent(this))
            {
                _advisor = instructor;

                instructor.AdvisedStudents.Add(this);
                

                Console.WriteLine($"Инструктор {instructor.FirstName} {instructor.LastName} присвоен");
            }

        }

        
        public override decimal CalculateTuition()
        {
            if (HasAssistantship) return 100000m;
            else return 150000m;
        }


        protected bool ValidateThesisProgress()
        {
            if (string.IsNullOrEmpty(_thesisTitle))
            {
                Console.WriteLine("Тезис пустой");
                return false;
            } else if (_advisor is null)
            {
                Console.WriteLine("Наставник не присвоен");
                return false;
            }
            return true;
        }

        public override int GetAccessLevel()
        {
            return 2;
        }

        public override bool SubmitAssignment(string courseCode, Assignment assignment)
        {
            if (!ValidateThesisProgress())
            {
                return false;
            }

            if (assignment.Attachments == null || assignment.Attachments.Count == 0)
            {
                Console.WriteLine("Нет прикреплённых файлов");
                return false;
            }

            return base.SubmitAssignment(courseCode, assignment);
        }

        

        public virtual string ConductResearch()
        {
            _researchProgress += 10;
            if (_researchProgress > 100) _researchProgress = 100;

            return $"Прогресс: {_researchProgress}% | Тема: {_thesisTitle} | Область: {_researchArea} | Публикаций: {_publications.Count}";
        }

        public virtual void PublishPaper(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Название не задано");
                return;
            }

            _publications.Add(title);
            Console.WriteLine($"Публикация зарегистрирована: {title}");
        }

    }
}
