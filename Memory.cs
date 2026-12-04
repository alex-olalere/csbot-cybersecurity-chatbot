using System;
using System.Collections.Generic;
using System.Text;

namespace CSBot_Part2
{
    // Stores username, favourite, and questions asked
    internal class Memory
    {
        public static string userName;
        public static string favouriteTopic = "";
        public static Dictionary <string, List<string>> topicQuestionCount = new Dictionary<string, List<string>>();
    }
}
