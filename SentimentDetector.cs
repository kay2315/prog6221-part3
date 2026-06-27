using System.Collections.Generic;

namespace CyberSecurityChatbot
{
    public enum Sentiment
    {
        Neutral,
        Worried,
        Curious,
        Frustrated,
        Happy
    }

    public class SentimentDetector
    {
        private Dictionary<Sentiment, List<string>> _triggers;

        public SentimentDetector()
        {
            _triggers = new Dictionary<Sentiment, List<string>>()
            {
                {
                    Sentiment.Worried,
                    new List<string>()
                    {
                        "worried",
                        "scared",
                        "afraid",
                        "nervous"
                    }
                },

                {
                    Sentiment.Curious,
                    new List<string>()
                    {
                        "curious",
                        "interested",
                        "how"
                    }
                },

                {
                    Sentiment.Frustrated,
                    new List<string>()
                    {
                        "confused",
                        "annoyed",
                        "frustrated"
                    }
                },

                {
                    Sentiment.Happy,
                    new List<string>()
                    {
                        "great",
                        "thanks",
                        "awesome"
                    }
                }
            };
        }

        public Sentiment Detect(string input)
        {
            input = input.ToLower();

            foreach (var item in _triggers)
            {
                foreach (var word in item.Value)
                {
                    if (input.Contains(word))
                    {
                        return item.Key;
                    }
                }
            }

            return Sentiment.Neutral;
        }

        public string GetSentimentResponse(Sentiment sentiment)
        {
            switch (sentiment)
            {
                case Sentiment.Worried:
                    return "I understand your concern. ";

                case Sentiment.Curious:
                    return "That's a great question. ";

                case Sentiment.Frustrated:
                    return "Don't worry, cybersecurity can be confusing sometimes. ";

                case Sentiment.Happy:
                    return "I'm glad you're enjoying learning about cybersecurity. ";

                default:
                    return "";
            }
        }
    }
}