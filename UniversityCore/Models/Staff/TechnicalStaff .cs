using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityCore.Models.Staff
{
    public class TechnicalStaff: Staff
    {
        protected string _specialization;
        private List<string> _certifications;

        public TechnicalStaff(string firstName, string lastName, string email, DateTime dateOfBirth, string position, string specialization) :
            base(firstName, lastName, email, dateOfBirth, position)
        {
            _specialization = specialization;
        }

        public string Specialization
        {
            get => _specialization;
            set => _specialization = value;
        }

        public override decimal CalculateSalary()
        {
            decimal bonusPerCertifications = 5000m;
            return base.CalculateSalary() + (_certifications.Count * bonusPerCertifications);
        }

        public override string GetJobDescription()
        {
            string baseJobDesc = base.GetJobDescription();
            baseJobDesc += $"Специализация: {_specialization}\n";
            return baseJobDesc;
        }
        public override string GetPersonInfo()
        {
            string baseInfo = base.GetPersonInfo();
            baseInfo += $"specialization: {_specialization}\n";
            return baseInfo;
        }
        public void AddCertification(string certification)
        {
            _certifications.Add(certification);
        }
    }
}
