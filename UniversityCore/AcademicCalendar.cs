using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityCore
{
    public readonly struct DateRange
    {
        public DateTime Start { get; }
        public DateTime End { get; }
        public DateRange(DateTime start, DateTime end)
        {
            Start = start;
            End = end;
        }
    }
    public static class AcademicCalendar
    {
        public static readonly DateTime SemesterStart = new DateTime(2026, 9, 1);
        public static readonly DateTime SemesterEnd = new DateTime(2026, 12, 25);
        private static readonly List<DateTime> _holidays;
        public static readonly Dictionary<string, DateRange> Semesters = new() 
        {
            ["2026-осень"] = new DateRange(new DateTime(2026, 9, 1), new DateTime(2026, 12, 25)),
            ["2027-весна"] = new DateRange(new DateTime(2027, 2, 7), new DateTime(2027, 6, 30)),
        };

        static AcademicCalendar()
        {
            _holidays = new List<DateTime>
            {
                new DateTime(2027, 1, 1),   // Новый год
                new DateTime(2027, 1, 7),   // Рождество
                new DateTime(2027, 2, 23),  // 23 февраля
                new DateTime(2027, 3, 8),   // 8 марта
            };
        }

        public static bool IsHoliday(DateTime date)
        {
            return _holidays.Contains(date.Date);
        }
        public static int GetWeekNumber(DateTime date)
        {
            int days = (date.Date - SemesterStart.Date).Days;
            return days / 7 + 1;
        }
    }
}
