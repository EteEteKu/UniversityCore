using System;
using System.Collections.Generic;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Courses
{
    public class LectureCourse : Course
    {
        private int _lectureHours;
        private int _recitationHours;

        public bool HasRecitation => _recitationHours > 0;

        public LectureCourse(string courseCode, string title, int credits, int semester, int maxStudents,
                             int lectureHours, int recitationHours)
            : base(courseCode, title, credits, semester, maxStudents)
        {
            _lectureHours = lectureHours;
            _recitationHours = recitationHours;
        }

        public int CalculateWorkload()
        {
            return _lectureHours + _recitationHours;
        }

        public override bool ValidateEnrollment(Student student)
        {

            int maxLoad = student.GetMaxCourseLoad();
            int currentLoad = student.CurrentCourses.Count;

            if (currentLoad >= maxLoad)
                return false;

            return true;
        }

        public void ScheduleLecture(Classroom room, TimeSlot slot)
        {
            if (room.CheckCapacity(EnrolledCount))
            {
                LogCourseActivity($"Лекция по курсу {CourseCode} ({Title}) назначена в ауд. {room.RoomNumber} (корпус {room.Building}) на время {slot.StartTime:HH:mm}–{slot.EndTime:HH:mm}, преподаватель: {slot.InstructorId ?? "не назначен"}.");
            }
        }

        public override string GetCourseInfo()
        {
            string baseInfo = base.GetCourseInfo();
            return baseInfo + $"\nЧасы лекций: {_lectureHours}, часы практик: {_recitationHours}";
        }

        public new Grade CalculateFinalGrade(Student student)
        {
            double lecturePart = 0.7 * 100.0;
            double practicePart = HasRecitation ? 0.3 * 100.0 : 0.0;

            var rubrics = new Dictionary<string, double>
            {
                { "Lectures", lecturePart },
                { "Practice", practicePart }
            };

            Console.WriteLine("[LectureCourse] Расчёт с весами: лекции 70%, практики 30%");
            return new Grade(GradeType.Homework, rubrics);
        }

        public virtual Grade CalculateFinalGrade(Student student, bool includeCurve)
        {
            double lecturePart = 0.7 * 100.0;
            double practicePart = HasRecitation ? 0.3 * 100.0 : 0.0;

            if (includeCurve)
            {
                lecturePart = Math.Min(100, lecturePart * 1.1);
                practicePart = Math.Min(100, practicePart * 1.1);
                Console.WriteLine("[LectureCourse] Применена кривая оценок (+10%)");
            }

            var rubrics = new Dictionary<string, double>
            {
                { "Lectures", lecturePart },
                { "Practice", practicePart }
            };

            return new Grade(GradeType.Homework, rubrics);
        }

        public new void PrintSyllabus()
        {
            Console.WriteLine($"[LectureCourse] Программа курса {CourseCode} — {Title}");
            Console.WriteLine($"  Лекции: {_lectureHours} ч.");
            Console.WriteLine($"  Практики: {_recitationHours} ч.");
        }
    }
}