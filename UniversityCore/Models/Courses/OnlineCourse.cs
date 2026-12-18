using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Courses
{
    public class OnlineCourse: Course
    {
        private string _platformUrl;
        public bool hasLiveClasses;
        public List<string> recordedLectures;
        public string TimeZone { get; set; }
        public OnlineCourse(string courseCode, string title, int credits, int semester, int maxStudents, string platformUrl, bool hasLiveClasses, string timezone) :
            base(courseCode, title, credits, semester, maxStudents)
        {
            _platformUrl = platformUrl;
            this.hasLiveClasses = hasLiveClasses;
            TimeZone = timezone;
            Console.WriteLine("OnlineCourse constructor");
        }

        public override bool ValidateEnrollment(Student student)
        {
          
            if (!base.ValidateEnrollment(student))
            {
                return false;
            }
            return true; 
        }

        public string GenerateMeetingLink()
        {
            return $"{_platformUrl.TrimEnd('/')}/{CourseCode}";
        
        }
        public virtual List<string> GetPlatformRequirements()
        {
            return new List<string>
                {
                    "Крутой интернет",
                    "Веб-браузер (Google Chrome, Firefox, Microsoft Edge или Safari)",
                    "Камера наверное",
                    "Операционная система: Windows 10/11, macOS  или Linux"
                };
        }
    }
}
