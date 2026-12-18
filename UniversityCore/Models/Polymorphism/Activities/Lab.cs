using System;
using System.Collections.Generic;
using UniversityCore.Models.Students;
using UniversityCore.Models.AcademicStaff;

namespace UniversityCore.Models.Activities
{
    public class Lab : AcademicActivity
    {
        private List<string> _requiredEquipment;
        private int _maxGroupSize;

        public Lab(string title, Course course, Instructor instructor,
                   int maxGroupSize, List<string> requiredEquipment = null)
            : base(title, course, instructor)
        {
            _maxGroupSize = maxGroupSize;
            _requiredEquipment = requiredEquipment ?? new List<string>();
        }

        public override bool Schedule(DateTime when, Classroom where)
        {
            return base.Schedule(when, where);
        }

        public new List<string> GetAcademicRequirements()
        {
            var requirements = new List<string>
            {
                $"Спецодежда обязательна (халаты, очки, перчатки)",
                $"Максимальный размер группы: {_maxGroupSize} человек"
            };

            if (_requiredEquipment.Count > 0)
            {
                requirements.Add($"Необходимое оборудование: {string.Join(", ", _requiredEquipment)}");
            }

            requirements.Add("Инструктаж по технике безопасности перед началом");

            return requirements;
        }

        public new virtual List<string> GetLabSafetyRules()
        {
            return new List<string>
            {
                "Не включать приборы без разрешения преподавателя",
                "При обнаружении неисправности немедленно сообщить",
                "После работы убрать рабочее место"
            };
        }
        
    }
}