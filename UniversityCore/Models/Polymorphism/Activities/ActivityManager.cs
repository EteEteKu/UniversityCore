using System;
using System.Collections.Generic;
using System.Text;
using UniversityCore.Models.Activities;

namespace UniversityCore.Models.Managers 
{
    public class ActivityManager
    {
        private List<UniversityActivity> _activities = new List<UniversityActivity>();

        public void ScheduleActivity(UniversityActivity activity, DateTime when, Classroom where)
        {
            if (activity.Schedule(when, where))
            {
                _activities.Add(activity);
            }

            activity.LogActivity();
        }


        public void ProcessActivities(UniversityActivity activity)
        {
            if (activity == null) return;

            Console.WriteLine(activity.GetActivityInfo());
            var participants = activity.GetParticipants();
            activity.SendNotifications();
        }

        public void ProcessActivities(List<UniversityActivity> activities)
        {
            if (activities == null) return;

            foreach (var act in activities)
            {
                ProcessActivities(act);
            }
        }

        public void ProcessActivities(UniversityActivity[] activities)
        {
            if (activities == null) return;

            var list = new List<UniversityActivity>(activities);
            ProcessActivities(list);
        }


        public string GenerateSchedule()
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== РАСПИСАНИЕ МЕРОПРИЯТИЙ ===");
            sb.AppendLine("\n--- Учебные ---");
            

            sb.AppendLine("\n--- Экзамены ---");
            foreach (var act in _activities)
            {
                if (act is Exam)
                    sb.AppendLine(act.GetActivityInfo());
            }

            sb.AppendLine("\n--- Общественные ---");
            foreach (var act in _activities)
            {
                if (act is SocialActivity)
                    sb.AppendLine(act.GetActivityInfo());
            }



            return sb.ToString();
        }

        public void CancelAll(string reason)
        {
            foreach (var act in _activities)
            {
                act.Cancel(reason);
            }
        }
    }
}