using System;
using System.Collections.Generic;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Finances
{
    public class TuitionPayment : Payment
    {
        private string _semester;
        private int _academicYear;
        private int _installmentNumber;
        private Student _student;
        public DateTime SemesterStartDate { get; set; }

        public TuitionPayment(decimal amount, string relatedPersonId, string paymentMethod,
                              string semester, int academicYear, int installmentNumber, Student student, DateTime semesterStartDate)
            : base(amount, relatedPersonId, paymentMethod)
        {
            _semester = semester;
            _academicYear = academicYear;
            _installmentNumber = installmentNumber;
            _student = student;
            SemesterStartDate = semesterStartDate;
        }

        public override bool Validate()
        {

            if (!base.Validate())
                return false;


            if (_student == null)
            {
                Console.WriteLine("Ошибка: студент не привязан к платежу.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(_semester))
            {
                Console.WriteLine("Ошибка: не указан семестр.");
                return false;
            }

            return true;
        }


        public override decimal CalculateFees()
        {

            TimeSpan difference = _date - SemesterStartDate;


            if (difference.TotalDays > 30)
            {
                return _amount * 0.05m;
            }

            return 0m; 
        }

        protected override void ApplyToAccount(string accountId)
        {
            base.ApplyToAccount(accountId);

            if (_student != null)
            {
                Console.WriteLine($"[TuitionPayment] Платёж {_transactionId} за {_semester} семестр записан в историю студента {_student.FirstName} {_student.LastName}.");

            }
        }

        public List<TuitionPayment> SplitIntoInstallments(int count)
        {

            List<TuitionPayment> installments = new List<TuitionPayment>();
            decimal installmentAmount = _amount / count;

            for (int i = 1; i <= count; i++)
            {
                var installment = new TuitionPayment(
                    installmentAmount,
                    RelatedPersonId,
                    PaymentMethod,
                    _semester,
                    _academicYear,
                    i, 
                    _student,
                    SemesterStartDate
                );
                installments.Add(installment);
            }

            return installments;
        }
    }
}