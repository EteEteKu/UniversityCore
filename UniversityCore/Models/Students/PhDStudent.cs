using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityCore.Models.AcademicStaff;

namespace UniversityCore.Models.Students
{
    public class PhDStudent: GraduateStudent
    {
        public string dissertationTopic;
        public List<Instructor> committeeMembers;
        public DateTime defenseDate;

        public PhDStudent(string firstName, string lastName, string email, DateTime dateOfBirth,
    int enrollmentYear, string major, string studentType,
int v, string thesisTitle, string researchArea, string v1) :
    base(firstName, lastName, email, dateOfBirth, enrollmentYear, major, studentType, thesisTitle, researchArea)
        {
        }

        public int CalculateTuition()
        {
            ValidateThesisProgress();
            return 0;
        }
        public void ScheduleDefense(DateTime date)
        {
            if (committeeMembers.Count >= 3) defenseDate = date;
            else Console.WriteLine("Количество участников меньше 3");
        }

        public void AddCommitteeMember(Instructor instructor)
        {
            if (committeeMembers.Contains(instructor)) Console.WriteLine("Инструктор уже есть в списке");
            else committeeMembers.Add(instructor);
        }
    }
}
