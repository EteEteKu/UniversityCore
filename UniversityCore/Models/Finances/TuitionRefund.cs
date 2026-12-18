using System;

namespace UniversityCore.Models.Finances
{
    public class TuitionRefund : Refund
    {
        private string _semester;
        private double _refundPercentage;

        public TuitionRefund(decimal amount, string relatedPersonId, string originalTransactionId, string refundReason, string semester, double refundPercentage)
            : base(amount, relatedPersonId, originalTransactionId, refundReason)
        {
            _semester = semester;
            _refundPercentage = refundPercentage;
        }

        public override decimal CalculateFees()
        {
            return _amount * (decimal)_refundPercentage / 100m;
        }

        public override bool Validate()
        {
            if (!base.Validate())
                return false;

            if (_refundPercentage < 0 || _refundPercentage > 100)
            {
                Console.WriteLine("Ошибка: процент возврата должен быть от 0 до 100.");
                return false;
            }

            return true;
        }
    }
}