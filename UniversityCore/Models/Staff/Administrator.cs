using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityCore.Models.Staff
{
    public class Administrator: Staff
    {
        private string _officeNumber;
        private List<string> _managedDepartments;
        public Administrator(string firstName, string lastName, string email, DateTime dateOfBirth, string position, string officeNumber) : 
            base(firstName, lastName, email, dateOfBirth, position)
        {
            this._officeNumber = officeNumber;
        }
        public override decimal CalculateSalary()
        {
            decimal bonusPerDepartment = 5000m; 
            return base.CalculateSalary() + (_managedDepartments.Count * bonusPerDepartment);
        }

        public override string GetJobDescription()
        {
            string baseJobDesc = base.GetJobDescription();
            baseJobDesc += "Список отделов:" + string.Join(", ", _managedDepartments) + "\n";
            return baseJobDesc;
        }
        public override string GetPersonInfo()
        {
            string baseInfo = base.GetPersonInfo();
            baseInfo += $"office number: {_officeNumber}\n";
            return baseInfo;
        }
        public void AddManagedDepartment(string department)
        {
            _managedDepartments.Add(department);
        }
    }
}
