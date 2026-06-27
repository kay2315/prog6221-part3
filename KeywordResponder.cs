using System;
using System.Collections.Generic;

namespace CyberSecurityChatbot
{
    public class KeywordResponder
    {
        private Dictionary<string, List<string>> _responses;
        private Random _random = new Random();

        public bool ContainsKeyword(string input, List<string> keywords)
        {
            input = input.ToLower();

            foreach (string keyword in keywords)
            {
                if (input.Contains(keyword.ToLower()))
                {
                    return true;
                }
            }

            return false;
        }


        public KeywordResponder()
        {
            _responses = new Dictionary<string, List<string>>()
            {
                {
                    "password", new List<string>
                    {
                        "Use strong and unique passwords for every account.",
                        "Avoid using personal information in passwords.",
                        "Enable two-factor authentication for extra security."
                    }
                },
                {
                    "phishing", new List<string>
                    {
                        "Be cautious of suspicious emails asking for personal information.",
                        "Do not click unknown links in emails or messages.",
                        "Verify the sender before opening attachments."
                    }
                },
                {
                    "privacy", new List<string>
                    {
                        "Review your privacy settings regularly.",
                        "Do not overshare personal information online.",
                        "Be careful with app permissions."
                    }
                },
                {
                    "scam", new List<string>
                    {
                        "Scammers often create urgency to trick victims.",
                        "Never share banking details with unknown people.",
                        "Always verify offers that seem too good to be true."
                    }
                },
                {
                    "malware", new List<string>
                    {
                        "Install antivirus software to protect your device.",
                        "Keep your software updated to prevent malware attacks."
                    }
                }
            };
        }

        // Existing cybersecurity response system
        public string GetResponse(string input)
        {
            input = input.ToLower();

            foreach (var key in _responses.Keys)
            {
                if (input.Contains(key))
                {
                    var responses = _responses[key];
                    return responses[_random.Next(responses.Count)];
                }
            }

            return null;
        }

        // =========================
        // NLP INTENT KEYWORDS
        // =========================

        public List<string> AddTaskKeywords = new List<string>
        {
            "add task",
            "add a task",
            "create task",
            "i need to",
            "set up",
            "enable"
        };

        public List<string> ReminderKeywords = new List<string>
        {
            "remind me",
            "reminder",
            "set reminder",
            "don't forget"
        };

        public List<string> QuizKeywords = new List<string>
        {
            "start quiz",
            "quiz me",
            "take quiz",
            "test my knowledge",
            "play game"
        };

        public List<string> LogKeywords = new List<string>
        {
            "show activity log",
            "show log",
            "what have you done",
            "recent actions"
        };

        
    }
}