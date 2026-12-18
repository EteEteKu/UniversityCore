using System;

namespace UniversityCore.Models.Finances
{
    public class OverpaymentRefund : Refund
    {
        private decimal _overpaidAmount;

        public OverpaymentRefund(string relatedPersonId, string originalTransactionId, string refundReason, decimal overpaidAmount)
            : base(overpaidAmount, relatedPersonId, originalTransactionId, refundReason)
        {
            _overpaidAmount = overpaidAmount;
            _amount = overpaidAmount; 
        }

        public override bool Validate()
        {
            if (!base.Validate())
                return false;

            if (_overpaidAmount <= 0)
            {
                Console.WriteLine("Ошибка: сумма переплаты должна быть больше 0.");
                return false;
            }

            return true;
        }
    }
}