using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityCore.Models.Courses
{
    public class HybridCourse : OnlineCourse
    {
        private List<int> _inPersonDays;
        private Classroom _classroom;




        public HybridCourse(string courseCode, string title, int credits, int semester, int maxStudents, string platformUrl, bool hasLiveClasses, string timezone, Classroom classroom, List<int> inPersonDays) :
            base(courseCode, title, credits, semester, maxStudents, platformUrl, hasLiveClasses, timezone)
        {
            _classroom = classroom;
            _inPersonDays = inPersonDays;
            Console.WriteLine("HybridCourse constructor");
        }

        public override List<string> GetPlatformRequirements()
        {
            var baseList = base.GetPlatformRequirements();
            baseList.Add("Ручки, карандаши и чета еще");
            return baseList;

        }

        public override int CalculateWorkload()
        {
            return base.CalculateWorkload() + _inPersonDays.Count * 2;
        }
        public void SwitchToFullyOnline()
        {
            _inPersonDays.Clear();
            _classroom = null;

            LogCourseActivity("Switched to fully online");
        }

    }   
}
