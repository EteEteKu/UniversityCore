using System;
using System.Collections.Generic;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Activities
{
    public class AdministrativeActivity : UniversityActivity
    {
        protected string _department;
        protected bool _requiredApproval;

        public AdministrativeActivity(string title, string department, bool requiredApproval)
            : base(title)
        {
            _department = department;
            _requiredApproval = requiredApproval;
        }

        public override string GetActivityInfo()
        {
            string baseInfo = base.GetActivityInfo();
            return baseInfo + $"\nОтдел: {_department} | Требует согласования: {(_requiredApproval ? "Да" : "Нет")}";
        }

        public override bool Schedule(DateTime when, Classroom where)
        {
            if (_requiredApproval)
            {
                Console.WriteLine($"[{Title}]да гсоопди мне лень уже. Это предупреждение!");
            }

            return base.Schedule(when, where);
        }
    }
}