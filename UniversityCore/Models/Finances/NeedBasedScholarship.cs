using System;
using System.Collections.Generic;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Finances
{
    public class NeedBasedScholarship : Scholarship
    {
        private decimal _maxFamilyIncome;
        private List<string> _requiredDocuments;
        private List<string> _providedDocuments = new();

        public NeedBasedScholarship(decimal amount, string relatedPersonId, string scholarshipName, string source, List<string> requirements, Student student, decimal maxFamilyIncome, List<string> requiredDocuments)
            : base(amount, relatedPersonId, scholarshipName, source, requirements, student)
        {
            _maxFamilyIncome = maxFamilyIncome;
            _requiredDocuments = requiredDocuments ?? new List<string>();
        }

        public override bool CheckEligibility(Student student)
        {
            if (!base.CheckEligibility(student))
                return false;

            if (!VerifyDocuments(_providedDocuments))
            {
                Console.WriteLine("Ошибка: не все необходимые документы предоставлены");
                return false;
            }

            return true;
        }

        public bool VerifyDocuments(List<string> providedDocuments)
        {
            if (providedDocuments.Count == 0)
            {
                Console.WriteLine("Ошибка: документы не предоставлены.");
                return false;
            }

            _providedDocuments = providedDocuments;

            foreach (var doc in _requiredDocuments)
            {
                if (!providedDocuments.Contains(doc))
                {
                    Console.WriteLine($"Ошибка: отсутствует документ '{doc}'.");
                    return false;
                }
            }

            return true;
        }
    }
}