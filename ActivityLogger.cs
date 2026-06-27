using System;
using System.Collections.Generic;

namespace CyberSecurityChatbot
{
    public static class ActivityLogger
    {
        private static List<string> logs = new List<string>();

        public static void Log(string message)
        {
            logs.Add(
                DateTime.Now.ToString("[HH:mm] ") +
                message);
        }

        public static string GetRecentLog()
        {
            if (logs.Count == 0)
                return "No activity recorded.";

            string result = "";

            foreach (string log in logs)
            {
                result += log + "\n";
            }

            return result;
        }
    }
}