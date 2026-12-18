using System;
using System.Collections.Generic;

namespace UniversityCore
{
    public struct TimeSlot
    {
        public TimeOnly StartTime { get; }
        public TimeOnly EndTime { get; }
        public string? CourseCode { get; }

        public string? InstructorId { get; }

        public TimeSlot(TimeOnly startTime, TimeOnly endTime, string courseCode, string instructorId)
        {
            if (endTime <= startTime)
                throw new ArgumentException("Время конца не может быть меньше начала");

            StartTime = startTime;
            EndTime = endTime;
            CourseCode = courseCode;
            InstructorId = instructorId;
        }
    }
    public class Classroom
    {
        public string RoomNumber { get; }
        public string Building { get; }
        public int Capacity { get; }
        public List<string> Equipment { get; }

        public static readonly List<string> DefaultEquipment = new() { "Projector", "Whiteboard", "PC" };

        public Schedule CurrentSchedule { get; } = new();

        public Classroom(string roomNumber, string building, int capacity, List<string>? equipment = null)
        {
            if (string.IsNullOrWhiteSpace(roomNumber)) throw new ArgumentException("roomNumber", nameof(roomNumber));
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));

            RoomNumber = roomNumber;
            Building = building;
            Capacity = capacity;
            Equipment = equipment ?? new List<string>(DefaultEquipment);
        }


        protected bool CheckEquipmentAvailability(List<string> required)
        {
            if (required is null) return true;
            foreach (var req in required)
                if (!Equipment.Contains(req)) return false;
            return true;
        }
        public bool CheckCapacity(int requiredStudents)
        {

            return Capacity >= requiredStudents;
        }
        public class Schedule
        {
            private readonly TimeSlot[,] _slots = new TimeSlot[7, 10];

            public bool BookSlot(int day, int slot, string courseCode)
            {
                ValidateIndices(day, slot);
                if (string.IsNullOrWhiteSpace(courseCode))
                    throw new ArgumentException("courseCode пуст", nameof(courseCode));

                if (_slots[day, slot].CourseCode is not null)
                    return false;

                _slots[day, slot] = new TimeSlot(
                    new TimeOnly(9 + slot, 0),
                    new TimeOnly(10 + slot, 0),
                    courseCode,
                    instructorId: "TBD");
                return true;
            }

            public bool BookSlot(int day, int slot, TimeSlot timeSlot)
            {
                ValidateIndices(day, slot);
                if (_slots[day, slot].CourseCode is not null) return false;
                _slots[day, slot] = timeSlot;
                return true;
            }

            public TimeSlot GetSlot(int day, int slot)
            {
                ValidateIndices(day, slot);
                return _slots[day, slot];
            }

            public List<int> GetAvailableSlots(int day)
            {
                if (day is < 0 or > 6)
                    throw new ArgumentOutOfRangeException(nameof(day));

                var result = new List<int>();
                for (int i = 0; i < 10; i++)
                    if (_slots[day, i].CourseCode is null)
                        result.Add(i);
                return result;
            }

            private static void ValidateIndices(int day, int slot)
            {
                if (day is < 0 or > 6) throw new ArgumentOutOfRangeException(nameof(day));
                if (slot is < 0 or > 9) throw new ArgumentOutOfRangeException(nameof(slot));
            }
        }
    }
}