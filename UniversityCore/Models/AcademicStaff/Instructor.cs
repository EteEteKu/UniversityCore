using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityCore.Models.Polymorphism.Assignments;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.AcademicStaff
{
    public class Instructor: Person
    {

        protected string _department;
        protected DateTime _hireDate;
        protected string _rank;
        protected List<Course> _courses= new();
        protected List<GraduateStudent> _graduateStudents = new();
        protected const decimal rpc = 1000m;
        public List<Course> AssignedCourses
        {
            get => _courses;
        }
        public List<GraduateStudent> AdvisedStudents
        {
            get => _graduateStudents;
        }

        public Instructor(string firstName, string lastName, string email, DateTime dateOfBirth, 
            string department, DateTime hireDate, string rank)
            :base(firstName, lastName, email, dateOfBirth)
        {
            _department = department;
            _hireDate = hireDate;
            _rank = rank;
        }

        public virtual bool CanSuperviseGradStudent(Student student = null)
        {
            if (student == null) return false;

            return (_rank == "MIDDLE" || _rank == "SENIOR")
                   && student is GraduateStudent; 
        }


        public virtual decimal CalculateSalary(decimal? bR = null) 
        {
            decimal rate = bR ?? _rank switch
            {
                "JUNIOR" => 30000m,
                "MIDDLE" => 50000m,
                "SENIOR" => 70000m,
                _ => 30000m
            };

            decimal creditsPay = 0;
            foreach (Course course in _courses)
            {
                creditsPay += course.Credits * rpc;
            }

            return rate + creditsPay;
        }


        public virtual int GetMaxTeachingLoad()
        {
            return _rank switch
            {
                "JUNIOR" => 2, 
                "MIDDLE" => 3, 
                "SENIOR" => 4, 
                _ => 1         
            };
        }
        public void AssignCourse(Course course)
        {
            if (course == null) return;
            if (_courses.Count < GetMaxTeachingLoad()){
                _courses.Add(course);
            }
            else
            {
                Console.WriteLine("Превышена макс учебная нагрузка");
            }
        }

        public override string GetPersonInfo()
        {
            string baseInfo = base.GetPersonInfo();
            baseInfo += $"departament: {_department}\n" +
                $"rank: {_rank}\n" +
                $"hire date: {_hireDate}\n";
            return baseInfo;
        }


        public override int GetAccessLevel()
        {
            return 3;
        }

        public override List<string> PerformDailyTasks()
        {
            var baseDaily = base.PerformDailyTasks();
            baseDaily.Add("Grade assignments");
            baseDaily.Add("Prepare lectures");
            baseDaily.Add("Hold office hours");
            return baseDaily;
        }

        public override string GenerateReport()
        {
            string curRep = base.GenerateReport();
            curRep += $"\nКурсы: {_courses.Count}";
            foreach (Course course in _courses)
            {
                curRep += $"\n- {course.CourseCode} {course.Title}";
            }
            return curRep;
        }


        public virtual bool GradeAssignment(Assignment assignment, Student student, Grade grade)
        {
            if (grade.Score < 0 || grade.Score > assignment.MaxScore)
            {
                Console.WriteLine($"Оценка должна быть от 0 до {assignment.MaxScore}");
                return false;
            }

            bool teachesCourse = false;
            foreach (Course course in _courses)
            {
                if (course.CourseCode == assignment.CourseCode)
                {
                    teachesCourse = true;
                    break;
                }
            }

            if (!teachesCourse)
            {
                Console.WriteLine($"Преподаватель не ведёт курс {assignment.CourseCode}");
                return false;
            }

            Console.WriteLine($"Оценка {grade.Score} выставлена студенту {student.FirstName} {student.LastName} за {assignment.Title}");
            return true;
        }

        public virtual List<string> PrepareLecture(Course course)
        {
            if (course == null) return new List<string>();

            return new List<string>
            {
                $"Конспект лекции по {course.CourseCode} {course.Title}",
                "Презентация",
                "Список литературы"
            };
        }
        public string AccessAdminPanel()
        {
            return "/admin/panel";
        }

    }
}
