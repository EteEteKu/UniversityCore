using System;
using System.Collections.Generic;
using UniversityCore;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Activities
{
    public class SportsEvent : SocialActivity
    {
        protected string _sport;
        protected List<string> _teams;
        protected bool _isCompetitive;

        public SportsEvent(string title, Student organizer, int maxParticipants,
                           string sport, List<string> teams, bool isCompetitive)
            : base(title, organizer, maxParticipants)
        {
            _sport = sport;
            _teams = teams ?? new List<string>();
            _isCompetitive = isCompetitive;
        }

        public override bool Schedule(DateTime when, Classroom where)
        {
            if (where is null)
            {
                Console.WriteLine($"[{Title}] Место не указано.");
                return false;
            }

            if (!where.CheckCapacity(_maxParticipants))
            {
                Console.WriteLine($"[{Title}] Аудитория {where.RoomNumber} слишком мала: " +
                                  $"вместимость {where.Capacity}, нужно {_maxParticipants}.");
                return false;
            }

            return base.Schedule(when, where);
        }

        public override string GetActivityInfo()
        {
            string baseInfo = base.GetActivityInfo();
            string teams = _teams.Count > 0 ? string.Join(", ", _teams) : "нет";
            string type = _isCompetitive ? "соревновательное" : "товарищеское";
            return baseInfo +
                   $" | Вид спорта: {_sport} | Команды: {teams} | Тип: {type}";
        }
    }
}