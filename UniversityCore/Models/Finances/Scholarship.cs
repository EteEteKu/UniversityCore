using System;
using System.Collections.Generic;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Finances
{
    public class Scholarship : Transaction
    {
        private string _scholarshipName;
        private string _source;
        private List<string> _requirements;


        private Student _student;

        public Scholarship(decimal amount, string relatedPersonId, string scholarshipName, string source, List<string> requirements, Student student)
            : base(amount, relatedPersonId)
        {
            _scholarshipName = scholarshipName;
            _source = source;
            _requirements = requirements ?? new List<string>();
            _student = student;
        }

        public virtual bool CheckEligibility(Student student)
        {

            if (student == null)
            {
                Console.WriteLine("Ошибка: студент не зачислен.");
                return false;
            }

            return true;
        }

        public override bool Process()
        {
            if (!CheckEligibility(_student))
                return false;

            bool success = base.Process(); 

            if (success)
            {
                Console.WriteLine($"[Scholarship] Стипендия '{_scholarshipName}' на сумму {_amount:C} применена к счёту студента {_student.FirstName} {_student.LastName}.");
            }

            return success;
        }

        public Scholarship RenewScholarship()
        {
            
            return new Scholarship(
                _amount,
                RelatedPersonId,
                _scholarshipName,
                _source,
                new List<string>(_requirements),
                _student
            );
        }
    }
}