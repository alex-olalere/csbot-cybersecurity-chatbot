using System;
using System.Collections.Generic;
using System.Text;

namespace CSBot_Part2
{
    internal class SentimentManager
    {
        public static string detectEmotion(string message)
        {
            // sArrays that stores wide range of emotion
            message = message.ToLower();
            string[] worried = { "worried", "scared", "nervous", "unsure", "anxious" };
            string[] frustrated = {"frustrated", "annoyed"};
            string[] confused = {"confused", "don't understand" };
            string[] curious = {"curious", "interested", "want to know"};

            if(worried.Any(Wkeyword => message.ToLower().Contains(Wkeyword)))
            {
                return "worried";
            }
            if (frustrated.Any(Fkeyword => message.ToLower().Contains(Fkeyword)))
            {
                return "frustrated";
            }
            if (curious.Any(Ckeyword => message.ToLower().Contains(Ckeyword)))
            {
                return "curious";
            }
            if (confused.Any(Ckeyword => message.ToLower().Contains(Ckeyword)))
            {
                return "confused";
            }
            return "neutral";
        }

        //Get the empathy message based on the emotion
        public static string GetEmpathyResponse(string emotion)
        {
            if (emotion == "worried")
            {
                return "I understand your concern. ";
            }
            else if (emotion == "frustrated")
            {
                return "I can see that you are frustrated";
            }
            else if (emotion == "curious")
            {
                return "That is a great question";
            }
            else if (emotion == "confused")
            {
                return "No problem, let me break it down for you. ";
            }
            return "";
        }
    }
}
