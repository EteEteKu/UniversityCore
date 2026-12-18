using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UniversityCore.Models.Finances
{
    public class Transaction
    {
        public enum TransactionStatus
        {
            Pending, Completed, Failed, Reversed
        }

        protected string _transactionId;
        protected decimal _amount;
        protected DateTime _date;
        protected TransactionStatus _status;
        public static int _counter = 0;
        public string RelatedPersonId { get; set; }

        protected void LogTransaction()
        {
            Console.WriteLine($"[{_date:yyyy-MM-dd HH:mm:ss}] ID: {_transactionId} | Сумма: {_amount:C} | Статус: {_status}");
        }

        public Transaction(decimal amount, string relatedPersonId)
        {
            _counter++;
            _transactionId = $"TRX-{_counter:D4}";
            _amount = amount;               
            _date = DateTime.Now;           
            _status = TransactionStatus.Pending;
            RelatedPersonId = relatedPersonId;
        }

        public virtual bool Process()
        {
            _status = TransactionStatus.Completed;
            LogTransaction();
            return true;
        }
        public virtual bool Validate()
        {
            return _amount > 0;
        }

        public virtual string GenerateReceipt()
        {
            return $"ID: {_transactionId} | Amount: {_amount:C} | Date: {_date:dd.MM.yyyy}";
        }

        public virtual decimal CalculateFees()
        {
            return 0m;
        }
    }
}
