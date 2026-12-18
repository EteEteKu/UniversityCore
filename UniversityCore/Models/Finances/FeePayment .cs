using System;

namespace UniversityCore.Models.Finances
{
    public class FeePayment : Payment
    {
        private string _feeType;
        private string _description;

        public FeePayment(decimal amount, string relatedPersonId, string paymentMethod, string feeType, string description)
            : base(amount, relatedPersonId, paymentMethod)
        {
            _feeType = feeType;
            _description = description;
        }

        public override decimal CalculateFees()
        {
            return _amount * 0.02m; 
        }
        public override string GenerateReceipt()
        {
            string baseReceipt = base.GenerateReceipt();
            baseReceipt += $"\nТип сбора: {_feeType}";
            baseReceipt += $"\nОписание: {_description}";
            return baseReceipt;
        }
    }
}