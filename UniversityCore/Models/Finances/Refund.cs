using System;

namespace UniversityCore.Models.Finances
{
    public class Refund : Transaction
    {
        private string _originalTransactionId;
        private string _refundReason;

        public Refund(decimal amount, string relatedPersonId, string originalTransactionId, string refundReason)
            : base(amount, relatedPersonId)
        {
            _originalTransactionId = originalTransactionId;
            _refundReason = refundReason;
        }

        public override bool Validate()
        {
            if (!base.Validate())
                return false;

            if (string.IsNullOrWhiteSpace(_originalTransactionId))
            {
                Console.WriteLine("Ошибка: не указан ID исходной транзакции.");
                return false;
            }

            return true;
        }

        public override bool Process()
        {
            bool success = base.Process();

            if (success)
            {
                Console.WriteLine($"[Refund] Транзакция {_originalTransactionId} переведена в статус Reversed.");
            }

            return success;
        }

        public override string GenerateReceipt()
        {
            string baseReceipt = base.GenerateReceipt();
            baseReceipt += $"\nПричина возврата: {_refundReason}";
            return baseReceipt;
        }
    }
}