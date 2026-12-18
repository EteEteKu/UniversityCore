using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityCore.Models.Staff
{
    public class Staff: Person
    {
        private string _department;
        private DateTime _hireDate;
        private string _position;

        public Staff(string firstName, string lastName, string email, DateTime dateOfBirth, string position) : base(firstName, lastName, email, dateOfBirth)
        {
            _position = position;
        }

        public virtual decimal CalculateSalary()
        {
            return 30000m;
        }
        public virtual string GetJobDescription()
        {
            string jobDesc = $"department: {_department}\n" +
                $"hire date: {_hireDate}\n" +
                $"position: {_position}\n";
            return jobDesc;
        }
        public override string GetPersonInfo()
        {
            string baseInfo = base.GetPersonInfo();
            baseInfo += $"department: {_department}\n" +
                        $"hire date: {_hireDate}\n" +
                        $"position: {_position}\n";
            return baseInfo;
        }

    }
}
