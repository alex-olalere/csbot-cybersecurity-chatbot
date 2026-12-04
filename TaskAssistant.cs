using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace CSBot_Part2
{
    internal class TaskAssistant
    {

        private static bool awaitingTitle = false;
        private static bool awaitingReminderDecision = false;
        private static bool awaitingReminderTime = false;
        private static int pendingTaskId = -1;

        public static bool IsAwaiting => awaitingTitle || awaitingReminderDecision || awaitingReminderTime;

        public static string Continue(string input)
        {
            if (awaitingTitle)
            {
                awaitingTitle = false;
                return CreateTask(input.Trim());
            }

            if (awaitingReminderDecision)
            {
                string lower = input.ToLower();
                var parsed = ParseReminder(input);
                if (parsed != null)
                {
                    awaitingReminderDecision = false;
                    return SetReminder(parsed.Value.text, parsed.Value.date);
                }

                if (lower.Contains("yes") || lower.Contains("sure") || lower.Contains("ok") || lower.Contains("yeah"))
                {
                    awaitingReminderDecision = false;
                    awaitingReminderTime = true;
                    return "Sure! In how many days would you like me to remind you?";
                }

                if (lower.Contains("no") || lower.Contains("nah") || lower.Contains("skip"))
                {
                    awaitingReminderDecision = false;
                    pendingTaskId = -1;
                    return "No problem - I won't set a reminder. Your task is saved.";
                }

                return "Would you like a reminder for this task? Please reply 'yes' or 'no'.";
            }

            if (awaitingReminderTime)
            {
                var parsed = ParseReminder(input);
                if (parsed != null)
                {
                    awaitingReminderTime = false;
                    return SetReminder(parsed.Value.text, parsed.Value.date);
                }
                return "Please give me a timeframe, like '3 days'";
            }

            return "";
        }

        public static string AddTaskCommand(string input)
        {
            string title = ExtractTitle(input);
            if (string.IsNullOrWhiteSpace(title))
            {
                awaitingTitle = true;
                return "Sure! What cybersecurity task would you like to add?";
            }
            return CreateTask(title);
        }

        private static string CreateTask(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                awaitingTitle = true;
                return "What task would you like to add?";
            }

            string description = GenerateDescription(title);
            try
            {
                int id = DbManager.AddTask(new TaskAttribute { Title = title, Description = description });
                pendingTaskId = id;
                awaitingReminderDecision = true;
                ActivityLog.Log($"Task added (#{id}): {title}");
                return $"Task added with the description \"{description}\" Would you like a reminder?";
            }
            catch (Exception ex)
            {
                return "I couldn't save the task to the database " ;
            }
        }
        
        private static string SetReminder(string text, DateTime? date)
        {
            try
            {
                DbManager.UpdateReminder(pendingTaskId, text, date);
                ActivityLog.Log($"Reminder set for task #{pendingTaskId}: {text}");
                pendingTaskId = -1;
                return $"Got it! I'll remind you {text}.";
            }
            catch (Exception ex)
            {
                pendingTaskId = -1;
                return "I couldn't save the reminder ";
            }
        }

        public static string ViewTasks()
        {
            try
            {
                var tasks = DbManager.GetAllTasks();
                if (tasks.Count == 0)
                    return "You have no saved tasks yet. Try: 'add task - Review privacy settings'.";

                var sb = new StringBuilder();
                sb.AppendLine("YOUR CYBERSECURITY TASKS");
                sb.AppendLine("------------------------");
                foreach (var t in tasks)
                {
                    sb.AppendLine($"#{t.Id} [{t.Status}] {t.Title}");
                    sb.AppendLine($"      {t.Description}");
                    if (!string.IsNullOrEmpty(t.Reminder))
                    {
                        string when = t.ReminderDate.HasValue ? $" (on {t.ReminderDate.Value:yyyy-MM-dd})" : "";
                        sb.AppendLine($"      Reminder: {t.Reminder}{when}");
                    }
                }
                sb.AppendLine("Tip: 'complete task <id>' or 'delete task <id>'.");
                ActivityLog.Log("Viewed the task list");
                return sb.ToString().TrimEnd();
            }
            catch (Exception ex)
            {
                return "I couldn't read your tasks";
            }
        }

        public static string CompleteTask(string input)
        {
            int id = ExtractNumber(input);
            if (id < 0)
                return "Which task should I complete? Try 'complete task 2'.";
            try
            {
                if (!DbManager.MarkComplete(id))
                    return $"I couldn't find a task with ID {id}.";
                ActivityLog.Log($"Task #{id} marked as completed");
                return $"Task #{id} marked as completed. Well done!";
            }
            catch (Exception ex)
            {
                return "I couldn't update the task";
            }
        }

        public static string DeleteTask(string input)
        {
            int id = ExtractNumber(input);
            if (id < 0)
                return "Which task should I delete? Try 'delete task 2'.";
            try
            {
                if (DbManager.DeleteTask(id))
                    return $"I couldn't find a task with ID {id}.";
                ActivityLog.Log($"Task #{id} deleted");
                return $"Task #{id} has been deleted.";
            }
            catch (Exception ex)
            {
                return "I couldn't delete the task. ";
            }
        }

        public static string CheckReminders()
        {
            try
            {
                var due = DbManager.GetDueReminders();
                if (due.Count == 0) return "";

                var sb = new StringBuilder();
                sb.AppendLine("Reminder! These tasks are now due:");
                foreach (var t in due)
                    sb.AppendLine($"   #{t.Id} {t.Title}");
                return sb.ToString().TrimEnd();
            }
            catch { return ""; }
        }

        private static string ExtractTitle(string input)
        {
            string result = input;
            string lower = input.ToLower();
            string[] triggers = { "add a task", "add task", "new task", "create task",
                                  "set a task", "make a task", "remind me to" };

            foreach (var tr in triggers)
            {
                int idx = lower.IndexOf(tr);
                if (idx >= 0)
                {
                    result = result.Substring(idx + tr.Length);
                    break;
                }
            }
            return result.Trim().TrimStart('-', ':', ' ').Trim();
        }

        private static int ExtractNumber(string input)
        {
            var m = Regex.Match(input, @"\d+");
            return m.Success ? int.Parse(m.Value) : -1;
        }
        private static (string text, DateTime? date)? ParseReminder(string input)
        {
            string t = input.ToLower();

            if (t.Contains("tomorrow")) return ("tomorrow", DateTime.Today.AddDays(1));
            if (t.Contains("next week")) return ("in 1 week", DateTime.Today.AddDays(7));

            var m = Regex.Match(t, @"(\d+)\s*(day|days|week|weeks|month|months)");
            if (m.Success)
            {
                int n = int.Parse(m.Groups[1].Value);
                string unit = m.Groups[2].Value;
                if (unit.StartsWith("day")) return ($"in {n} day{(n == 1 ? "" : "s")}", DateTime.Today.AddDays(n));
                if (unit.StartsWith("week")) return ($"in {n} week{(n == 1 ? "" : "s")}", DateTime.Today.AddDays(n * 7));
                return ($"in {n} month{(n == 1 ? "" : "s")}", DateTime.Today.AddMonths(n));
            }
            return null;
        }

        private static string GenerateDescription(string title)
        {
            string t = title.ToLower();
            if (t.Contains("privacy"))
                return "Review account privacy settings to ensure your data is protected.";
            if (t.Contains("two-factor") || t.Contains("two factor") || t.Contains("2fa") || t.Contains("authentication"))
                return "Enable two-factor authentication to add an extra layer of security to your account.";
            if (t.Contains("password"))
                return "Update your passwords to strong, unique ones and store them securely.";
            if (t.Contains("update") || t.Contains("software") || t.Contains("patch"))
                return "Install the latest software and security updates to patch known vulnerabilities.";
            if (t.Contains("backup") || t.Contains("back up"))
                return "Back up your important data to a secure, separate location.";
            if (t.Contains("antivirus") || t.Contains("scan"))
                return "Run an antivirus scan and keep your protection software up to date.";
            if (t.Contains("phishing") || t.Contains("email"))
                return "Stay alert for phishing emails and avoid clicking suspicious links or attachments.";
            return $"{title} - a cybersecurity task to help keep you safe online.";
        }

       
    } 
}
