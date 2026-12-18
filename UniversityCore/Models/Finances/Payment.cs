using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityCore.Models.Finances
{
    public class Payment : Transaction
    {
        private string _paymentMethod;
        private string _confirmationNumber;
        public string ConfirmationNumber => _confirmationNumber;
        public string PaymentMethod => _paymentMethod;

        public bool IsRecurring { get; set; } 

        public Payment(decimal amount, string relatedPersonId, string paymentMethod)
            : base(amount, relatedPersonId)
        {
            _paymentMethod = paymentMethod;

        }

        public override bool Process()  
        {
            if (base.Validate())
            {
                _confirmationNumber = $"CONF-{DateTime.Now:yyyyMMddHHmmss}";
                ApplyToAccount("DefaultAccount");
                return base.Process();
            }
            return false;
        }
        protected virtual void ApplyToAccount(string accountId)
        {
            Console.WriteLine($"[Payment] Платёж {_transactionId} на сумму {_amount}  к счёту {accountId}.");
        }

        public override string GenerateReceipt()
        {
            string baseReceipt = base.GenerateReceipt();

            baseReceipt += $"\nМетод оплаты: {_paymentMethod}";
            baseReceipt += $"\nНомер подтверждения: {_confirmationNumber}";


            return baseReceipt;
        }
    }
}
