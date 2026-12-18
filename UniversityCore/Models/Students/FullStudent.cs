using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityCore.Models.Students
{
    public class FullStudent: Student 
    {

        public static int _id;
        public FullStudent(string firstName, string lastName, string email, DateTime dateOfBirth,
            int enrollmentYear, string major, string studentType, int classYear, string minor, string thesisTitle, string researchArea)
        : base(firstName, lastName, email, dateOfBirth, enrollmentYear, major, studentType)
        {
            _id++;

        }
    }
}
