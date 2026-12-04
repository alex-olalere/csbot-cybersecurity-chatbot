using System;
using System.Collections.Generic;
using System.Text;

namespace CSBot_Part2
{
    internal class Quiz
    {
        private class questionAttribute
        {
            // Each question attribute
            public string Text;
            public string[] Options;
            public char Answer;
            public string Explanation;
        }

        //Contains the list of questions and set the right answer for each
        private static readonly List<questionAttribute> questions = new List<questionAttribute>
        {
            new questionAttribute { Text = "What is phishing?",
                    Options = new[] { "A) A type of antivirus",
                                      "B) A social-engineering attack using fake messages",
                                      "C) A firewall setting",
                                      "D) A password manager" }, Answer = 'B',
                    Explanation = "Phishing tricks people into giving up information using messages that look legitimate." },

            new questionAttribute { Text = "Which of these is the strongest password?",
                    Options = new[] { "A) password123",
                                      "B) JohnSmith",
                                      "C) Tr0ub4dor&3xK!",
                                      "D) 12345678" }, Answer = 'C',
                    Explanation = "Long passwords that mix letters, numbers and symbols are far harder to crack." },

            new questionAttribute { Text = "What does MFA stand for?",
                    Options = new[] { "A) Multiple File Access",
                                      "B) Multi-Factor Authentication",
                                      "C) Managed Firewall Application",
                                      "D) Main Frame Access" }, Answer = 'B',
                    Explanation = "Multi-Factor Authentication adds a second check on top of your password." },

            new questionAttribute { Text = "What is malware?",
                    Options = new[] { "A) Friendly helper software",
                                      "B) Malicious software designed to harm systems",
                                      "C) A web browser",
                                      "D) A backup tool" }, Answer = 'B',
                    Explanation = "Malware is any software written to damage or gain unauthorised access to a system." },

            new questionAttribute { Text = "An unexpected email asks for your password. You should:",
                    Options = new[] { "A) Reply with your password",
                                      "B) Click the link quickly",
                                      "C) Ignore it and verify with the company directly",
                                      "D) Forward it to friends" }, Answer = 'C',
                    Explanation = "Legitimate companies never ask for your password by email - always verify directly." },

            new questionAttribute { Text = "Which of these best helps protect against malware?",
                    Options = new[] { "A) Disabling your antivirus",
                                      "B) Keeping your software updated",
                                      "C) Opening unknown attachments",
                                      "D) Using one password everywhere" }, Answer = 'B',
                    Explanation = "Updates patch the security holes that malware relies on to get in." },

            new questionAttribute { Text = "What is a firewall?",
                    Options = new[] { "A) A physical wall around servers",
                                      "B) A system that monitors and controls network traffic",
                                      "C) A type of malware",
                                      "D) A kind of password" }, Answer = 'B',
                    Explanation = "A firewall filters network traffic and blocks suspicious connections." },

            new questionAttribute { Text = "Ransomware typically:",
                    Options = new[] { "A) Speeds up your PC",
                                      "B) Locks or encrypts files and demands payment",
                                      "C) Improves your security",
                                      "D) Backs up your data automatically" }, Answer = 'B',
                    Explanation = "Ransomware encrypts your files and demands payment to unlock them." },

            new questionAttribute { Text = "What is the best practice for passwords across accounts?",
                    Options = new[] { "A) Reuse the same password everywhere",
                                      "B) Use a unique password for each account",
                                      "C) Share them with colleagues",
                                      "D) Write them on a sticky note" }, Answer = 'B',
                    Explanation = "Unique passwords stop one breach from unlocking all of your accounts." },

            new questionAttribute { Text = "What is a VPN used for?",
                    Options = new[] { "A) Slowing down your internet",
                                      "B) Encrypting your connection and protecting privacy",
                                      "C) Deleting files",
                                      "D) Replacing your antivirus" }, Answer = 'B',
                    Explanation = "A VPN encrypts your traffic, keeping it private on untrusted networks." },

            // ---- True / False questions ----
            new questionAttribute { Text = "True or False: Using the same strong password on every account is perfectly safe.",
                    Options = new[] { "A) True",
                                      "B) False" }, Answer = 'B',
                    Explanation = "Even a strong password is risky if reused - one leak then exposes every account." },

            new questionAttribute { Text = "True or False: Public Wi-Fi is always safe for online banking.",
                    Options = new[] { "A) True",
                                      "B) False" }, Answer = 'B',
                    Explanation = "Public Wi-Fi can be intercepted; use mobile data or a VPN for sensitive tasks." },

            new questionAttribute { Text = "True or False: Two-factor authentication makes an account harder to break into.",
                    Options = new[] { "A) True",
                                      "B) False" }, Answer = 'A',
                    Explanation = "Even if your password is stolen, an attacker still needs the second factor." },
        };
        

        private static int index = 0; //tracks the number of question
        private static int score = 0;
        public static bool IsActive { get; private set; } = false; //checks if the game or quiz is running

       //Display quiz information when the quiz launches
        public static string Start()
        {
            index = 0;
            score = 0;
            IsActive = true;
            return "CYBER QUIZ TIME!\n" +
                   "Answer each question with A, B, C or D (for True/False, A = True, B = False).\n" +
                   "Type 'quit' to stop.\n\n" +
                   CurrentQuestion();
        }

        // Ensures that correct answer format is used and increment the score 
        public static string Answer(string input)
        {
            string lower = input.ToLower();
            if (lower.Contains("quit") || lower.Contains("stop") || lower.Contains("exit"))
            {
                IsActive = false;
                ActivityLog.Log($"Quiz ended early (score {score}/{index})");
                return $"Quiz ended. You scored {score} out of {index} answered.";
            }

            char choice = ParseChoice(input, questions[index].Options.Length);
            if (choice == '?')
                return "Please answer with one of the letters shown.\n\n" + CurrentQuestion();

            questionAttribute q = questions[index];
            bool correct = (choice == q.Answer);
            if (correct) score++;

            string feedback = (correct ? "Correct! " : $"Not quite - the correct answer is {q.Answer}. ")
                              + q.Explanation;

            index++;

            if (index >= questions.Count)
            {
                IsActive = false;
                ActivityLog.Log($"Quiz completed (score {score}/{questions.Count})");
                return $"{feedback}\n\nQuiz complete! You scored {score}/{questions.Count}. {Rating()}";
            }

            return $"{feedback}\n\n{CurrentQuestion()}";
        }

        private static string CurrentQuestion()
        {
            questionAttribute q = questions[index];
            return $"Question {index + 1} of {questions.Count}:\n{q.Text}\n" + string.Join("\n", q.Options);
        }

        // Returns the first valid option letter found in the answer.
        // optionCount limits how far down the alphabet is accepted
        // (2 options -> A/B only, 4 options -> A/B/C/D).
        private static char ParseChoice(string input, int optionCount)
        {
            string valid = "ABCD".Substring(0, optionCount);
            foreach (char c in input.Trim().ToUpper())
                if (valid.Contains(c)) return c;
            return '?';
        }

        //calculate score percentage and gives feedback based on the score
        private static string Rating()
        {
            double pct = (double)score / questions.Count;
            if (pct >= 0.8) return "Excellent - you're cyber-savvy!";
            if (pct >= 0.5) return "Good effort - keep learning!";
            return "Keep practising your cybersecurity basics!";
        }
    }
}

      