using System;
using System.Collections.Generic;
using UniversityCore.Models.Students;

namespace UniversityCore.Models.Activities
{
    public class ClubMeeting : SocialActivity
    {
        private string _clubName;
        private List<string> _meetingTopics;

        public ClubMeeting(string title, Student organizer, int maxParticipants,
                           string clubName, List<string> meetingTopics)
            : base(title, organizer, maxParticipants)
        {
            _clubName = clubName;
            _meetingTopics = meetingTopics ?? new List<string>();
        }

        public override string GetActivityInfo()
        {
            string baseInfo = base.GetActivityInfo();

            string topics = _meetingTopics.Count > 0
                ? string.Join(", ", _meetingTopics)
                : "темы не заданы";

            return baseInfo + $"\nКлуб: {_clubName} | Темы: {topics}";
        }

        public override void SendNotifications()
        {
            base.SendNotifications();

            Console.WriteLine($"[{Title}] Напоминание от клуба '{_clubName}':");
            Console.WriteLine($"  Не забудьте подготовиться к следующей встрече!");

            if (_meetingTopics.Count > 0)
            {
                Console.WriteLine($"  Будем обсуждать: {_meetingTopics[0]}");
            }
        }
    }
}