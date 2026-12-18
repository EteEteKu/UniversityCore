using UniversityCore.Models.Students;

namespace UniversityCore.Models.AcademicStaff
{
    public class AssistantProfessor: Instructor
    {
        private const decimal BASERATE = 50000m;
        public AssistantProfessor(string firstName, string lastName, string email, DateTime dateOfBirth,
            string department, DateTime hireDate, string rank) : base(firstName, lastName, email, dateOfBirth, department, hireDate, rank)
        {

        }

        public override decimal CalculateSalary(decimal? bR = null)
        {
            return base.CalculateSalary(BASERATE);

        }

        public override int GetMaxTeachingLoad()
        {
            return 3;
        }
        public override bool CanSuperviseGradStudent(Student student = null)
        {
            return false;
        }
    }
}
