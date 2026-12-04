using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace CSBot_Part2
{
    internal class BotLaucher
    {
        static bool hasUserName = false; // Tracks whether the chatbot has already received the user name.
        static string currentTopic = ""; //Stores the currently selected topic
        static bool firstQuestionAsked = false; //Track whether the first question has been asked or not
        static string lastQuestionAsked = "";  //stores the user's last question
        static bool waitingForDecision = false; 
        static bool justBecameFavourite = false;  // tracks whether the current topic became the favourite topic

        //Lists of follow up phrases the user can use
        static string[] followUps = {"give me another tip",
                                     "explain more",
                                     "yes",
                                     "tell me more",
                                     "more info",
                                     "go on"};

        // Acts like the main method that processes all the user input
        public static string ProcessInput (string input)
        {
            try
            {
                //prevent empty messages from being processed
                if (string.IsNullOrWhiteSpace(input))
                {
                    return "Please enter something";
                }
                //Ask for the username if it has not being processed and store the timestamp for when user start using the bot
                if (!hasUserName)
                {
                    Memory.userName = input;
                    hasUserName = true;
                    ActivityLog.Log($"Session started for user '{Memory.userName}'");

                    string greeting = "Hello " + Memory.userName + " How can I assit you today?";
                    string options = "CyberSecurity Topics" + "\n" +
                                  "1. Social Engineering" + "\n" +
                                  "2. Malware" + "\n" +
                                  "3. Password Security" + "\n" +
                                  "Type the number of topic your question is based on or ask your own question" + "\n" +
                                  "Type 'Quit' to exit the bot";
                    return greeting + "\n" + options;
                }
                if (string.Equals(input, "Quit", StringComparison.OrdinalIgnoreCase))
                {
                    ActivityLog.Log("User quit the chatbot");
                    return $"Bye {Memory.userName}! Stay safe online.";
                }

                //// Part 3 
                // checks if quiz is currently running
                if (Quiz.IsActive)
                {
                    return Quiz.Answer(input);
                }
                //checks if user wants to add a task from user input
                if(TaskAssistant.IsAwaiting)
                {
                    return TaskAssistant.Continue(input);
                }
               
                //detect user intention in user inputs and process users requests
                switch (NLP_KeywordRecognition.Detect(input))
                {
                    case NLP_KeywordRecognition.Intent.CompleteTask:
                        return TaskAssistant.CompleteTask(input);
                    case NLP_KeywordRecognition.Intent.DeleteTask:
                        return TaskAssistant.DeleteTask(input);
                    case NLP_KeywordRecognition.Intent.ViewTasks:
                        return TaskAssistant.ViewTasks();
                    case NLP_KeywordRecognition.Intent.AddTask:
                        return TaskAssistant.AddTaskCommand(input);
                    case NLP_KeywordRecognition.Intent.StartQuiz:
                        ActivityLog.Log("Quiz started");
                        return Quiz.Start();
                    case NLP_KeywordRecognition.Intent.ViewLog:
                        return ActivityLog.GetLog();
                }
                   


                //checks whether the user selected a topic number
                if (int.TryParse(input, out int topicNum))
                {
                    if (topicNum >= 1 && topicNum <= 3)
                    {
                        currentTopic = topicNum.ToString(); //save the selected topic
                        firstQuestionAsked = true;
                        ActivityLog.Log($"Topic selected: {topicNames(currentTopic)}");
                        return $"you have selcted {topicNames(currentTopic)}. What question do you have regarding this topic";
                    }

                    else
                    {
                        currentTopic = "";
                        return "invalid selection. Please enter a number betweeb 1 and 3";
                    }

                }

                //checks if the input contains any keyword that is used to return to the main menu
                string menu = input.Trim().ToLower();
                if(menu == "menu" || menu == "main menu" || menu == "back" || menu == "go back" ||
                    menu == "home" || menu == "change topic" || menu == "different topic" ||
                    menu == "exit topic" || menu == "new topic" || menu == "start over")
                {
                    currentTopic = "";
                    return "Sure - back to the main menu.\n" +
                             "CyberSecurity Topics" + "\n" +
                                  "1. Social Engineering" + "\n" +
                                  "2. Malware" + "\n" +
                                  "3. Password Security" + "\n" +
                                  "Type the number of topic your question is based on or ask your own question" + "\n" +
                                  "Type 'Quit' to exit the bot";
                }

                //Handle follow-up requests 
                if (!string.IsNullOrEmpty(currentTopic) && followUps.Any(keyword => input.ToLower().Contains(keyword)))
                {
                    ResponseManager Manager = new ResponseManager();
                    waitingForDecision = true;
                    return Manager.Responses(currentTopic, lastQuestionAsked) + "\n" + "Do you need more details?";
                }

                // Handle situations where the suer says no or stop
                if (input.ToLower().Contains("no") || input.ToLower().Contains("stop"))
                {
                    waitingForDecision = false;
                    return $"Okay {Memory.userName}, would you like to explore other cybersecurity topics (by pressing the number of topic you want to explore)" + "\nor type 'Quit' to exit";
                }

                // process question related to a selected topic
                if (!string.IsNullOrEmpty(currentTopic))
                {
                    lastQuestionAsked = input;
                    if (!Memory.topicQuestionCount.ContainsKey(currentTopic)) // saves the question in the memory
                        Memory.topicQuestionCount[currentTopic] = new List<string>();

                    Memory.topicQuestionCount[currentTopic].Add(input);

                    // set  favourite topic after 3 question
                    if (Memory.topicQuestionCount[currentTopic].Count == 3 && string.IsNullOrEmpty(Memory.favouriteTopic))
                    {
                        Memory.favouriteTopic = currentTopic;
                        justBecameFavourite = true;
                    }

                    ResponseManager Manager1 = new ResponseManager();
                    waitingForDecision = true;

                    string emotion1 = SentimentManager.detectEmotion(input);
                    string botAnswer1 = Manager1.Responses(currentTopic, input);
                    string finalResponse1 = botAnswer1;

                    ActivityLog.Log($"Answered a question on {topicNames(currentTopic)}");

                    // Only add emapthy if sentiment is emotion is detected
                    if (emotion1 != "neutral")
                    {
                        string empathyMessage = SentimentManager.GetEmpathyResponse(emotion1);
                        finalResponse1 = empathyMessage + botAnswer1;
                    }

                    //Notifies the user when a favourite topic detected
                    if (justBecameFavourite)
                    {
                        justBecameFavourite = false;
                        return Manager1.Responses(currentTopic, input) + "\n" + $"I have noticed that you asked many questions about {topicNames(Memory.favouriteTopic)}. It seems like it is your favourite topic ";
                    }
                    if (emotion1 == "neutral")
                    {
                        return finalResponse1 + "\n" + "Would you like more information?";
                    }
                    else
                    {
                        return finalResponse1;
                    }
                }
                //processes general questions without selected topic
                ResponseManager Manager2 = new ResponseManager();

                string emotion = SentimentManager.detectEmotion(input);
                string botAnswer = Manager2.Responses("0", input);
                string finalResponse = botAnswer;

                if (emotion != "neutral")
                {
                    string empathyMessage = SentimentManager.GetEmpathyResponse(emotion);
                    finalResponse = empathyMessage + botAnswer;
                }
                return finalResponse;
            }
            //Handle unexpected errors
            catch(Exception ex)
            {
                ActivityLog.Log("An unexpected error occurred: " + ex.Message);
                return "unexpected error has occured";
            } 
        }

        // Converts topic numbers into readable topic number
        public static string topicNames(string input)
        {
            if(input == "1")
            {
                return "Social engineering";
            }
            else if (input == "2")
            {
                return "Malware";
            }
            else if (input == "3")
            {
                return "Password Security";
            }
            else
            {
                return "Unknown topic";
            }
        }  
    }
}

