using System;
using System.Collections.Generic;
using System.Text;

namespace CSBot_Part2
{
    internal class ActivityLog
    {
        //Temporaraily stores  all action taken by the user when the chatbot is being used
        private static readonly List<String> activities = new List<String>();
       
        //Assign each activity stored in list with a timestamp
        public static void Log(string action)
        {
            string activity = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {action}";
            activities.Add(activity);
        }
        
        //Displays the latest 15  activity log
        public static string GetLog()
        {
            if (activities.Count == 0)
                return "No activity has been recorded yet";
            StringBuilder actions = new StringBuilder("Here is a summary of recent actions:\n");

            int start = Math.Max(0,activities.Count-15);
            int number = 1;
            for(int i = start; i<activities.Count; i++)
            {
                actions.Append($"{number++}.{activities[i]}\n");
            }
            return actions.ToString().TrimEnd();
        }

    }
}
