using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Courses
{
    public class LabCourse: Course
    {
        public int labHours;
        public int maxLabGroupSize;
        public List<string> requiredEquipment;

        private Dictionary<int, List<Student>> LabGroups;
        public LabCourse(string courseCode, string title, int credits, int semester, int maxStudents) :
            base(courseCode, title, credits, semester, maxStudents)
        {
            
        }

        public override int CalculateWorkload()
        {
            return base.CalculateWorkload() + labHours;
        }

        public List<string> GetRequiredResources()
        {
            return requiredEquipment;
        }

        protected bool CheckEquipmentAvailability()
        {
            return !(requiredEquipment.Count == 0);
        }

        public void AssignLabPartner(Student s1, Student s2)
        {
            int availableGroupKey = -1;

            foreach (var group in LabGroups)
            {
                if (group.Value.Count + 2 <= maxLabGroupSize)
                {
                    availableGroupKey = group.Key;
                    break; 
                }
            }
            if(availableGroupKey == -1) { 
    
                LabGroups[LabGroups.Count + 1] = new List<Student>();
            }
            List<Student> targetGroup = LabGroups[availableGroupKey];
            if (!targetGroup.Contains(s1)) targetGroup.Add(s1);
            if (!targetGroup.Contains(s2)) targetGroup.Add(s2);
            Console.WriteLine($"Студенты {s1.FirstName} и {s2.FirstName} добавлены в лабораторную группу №{availableGroupKey}");
        }
    }
}
