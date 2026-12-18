using System;

namespace UniversityCore.Models.Finances
{
    public class FinePayment : Payment
    {
        private string _reason;
        private DateTime _originalIncidentDate;

        public FinePayment(decimal amount, string relatedPersonId, string paymentMethod, string reason, DateTime originalIncidentDate)
            : base(amount, relatedPersonId, paymentMethod)
        {
            _reason = reason;
            _originalIncidentDate = originalIncidentDate;
        }

        public override bool Validate()
        {
            if (!base.Validate())
                return false;

            if (string.IsNullOrWhiteSpace(_reason))
            {
                Console.WriteLine("Ошибка: не указана причина штрафа.");
                return false;
            }

            return true;
        }

        public override decimal CalculateFees()
        {
            TimeSpan difference = DateTime.Now - _originalIncidentDate;
            if (difference.TotalDays > 60)
            {
                return _amount * 0.10m;
            }

            return 0m;
        }
    }
}