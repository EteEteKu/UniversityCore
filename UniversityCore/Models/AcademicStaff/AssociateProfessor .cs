using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.AcademicStaff
{
    public class AssociateProfessor: Instructor
    {
        private const decimal BASERATE = 70000m;
        public AssociateProfessor(string firstName, string lastName, string email, DateTime dateOfBirth,
            string department, DateTime hireDate, string rank) : base(firstName, lastName, email, dateOfBirth, department, hireDate, rank)
        {

        }

        public override decimal CalculateSalary(decimal? bR = null)
        {
            decimal total = base.CalculateSalary(bR ?? BASERATE);
            if (_courses.Count > 0)
            {
                total -= _courses[0].Credits * rpc;
            }

            return total;
        }


        public override int GetMaxTeachingLoad()
        {
            return 4;
        }
        public override bool CanSuperviseGradStudent(Student student = null)
        {
            return student != null && student.GetType() == typeof(GraduateStudent);
        }

    }
}
