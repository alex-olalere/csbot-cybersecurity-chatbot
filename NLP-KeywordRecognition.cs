using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace CSBot_Part2
{
    internal class NLP_KeywordRecognition
    {
        //Posted by Rafael Oliveira, "NLP in C# made easy with spaCy & Catalyst"
        //Source - https://theolivenbaum.medium.com/nlp-in-c-made-easy-with-spacy-catalyst-acc93e005f3d
        //Retrieved 2026-06-19

        public enum Intent {AddTask, ViewTasks, CompleteTask, DeleteTask, StartQuiz, ViewLog, None}

        //Convert  users input to lowwer case and remove all punctuations that the input can be detected by the "Detect" method
        private static string Normalize(string input)
        {
            input = input.ToLower();
            input = Regex.Replace(input, @"[^a-z0-9\s]", " ");
            input = Regex.Replace(input, @"\s+", " ").Trim();
            return input;
        }

        
        private static bool Has(string text, params string[] phrases)
        {
            foreach (var p in phrases)
                if (text.Contains(p))
                    return true;
            return false;
        }

        //Mapps out all keyword to a particular intent so the bot can process user request based on the intent detected
        public static Intent Detect(string input)
        {
            string t = Normalize(input);
            if (Has(t, "complete task", "mark task", "finish task", "completed task", "task done", "mark as done"))
                return Intent.CompleteTask;
            if (Has(t, "delete task", "remove task", "clear task", "cancel task"))
                return Intent.DeleteTask;

            if (Has(t, "show task", "view task", "my task", "list task", "see task", "display task"))
                return Intent.ViewTasks;

            if (Has(t, "add task", "new task", "create task", "set a task", "add a task", "make a task", "remind me to"))
                return Intent.AddTask;
            if (Has(t, "quiz", "mini game", "play game", "test me", "start game", "challenge"))
                return Intent.StartQuiz;
            if (Has(t, "activity log", "show log", "view log", "show activity", "action log", "recent actions", "bot history"))
                return Intent.ViewLog;
            
            return Intent.None;
        }
    }
}
