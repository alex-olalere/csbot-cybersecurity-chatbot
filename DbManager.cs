using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using MySql.Data.MySqlClient;

namespace CSBot_Part2
{

    // connect the chatbot to the database
    internal class DbManager
    {
        //Connection information or credentials to MySql database
        private static readonly string Server = Environment.GetEnvironmentVariable("CSBOT_DB_HOST") ?? "127.0.0.1";
        private static readonly string Port = Environment.GetEnvironmentVariable("CSBOT_DB_PORT") ?? "3306";
        private static readonly string User = Environment.GetEnvironmentVariable("CSBOT_DB_USER") ?? "root";
        // Set CSBOT_DB_PASSWORD on your machine; never commit real passwords.
        private static readonly string Password = Environment.GetEnvironmentVariable("CSBOT_DB_PASSWORD") ?? "";
        private const string DbName = "cyberBotDb";

        // cconnection string that point to the server to be used
        // Source - https://stackoverflow.com/a/1345523
        // Posted by rahul, modified by community. See post 'Timeline' for change history
        // Retrieved 2026-06-22, License - CC BY-SA 2.5

        private static string ServerConn => $"Server={Server};Port={Port};Uid={User};Pwd={Password};";
        //connection string that points to the database to be used 
        private static string DbConn => $"Server={Server};Port={Port};Database={DbName};Uid={User};Pwd={Password};";

        //Creates the database, the table and attribute
        public static bool Initialize(out string error)
        {
            error = "";
            try
            {
                using(var conn = new MySqlConnection(ServerConn))
                {
                    // Source - https://stackoverflow.com/a/1345523
                    // Posted by rahul, modified by community. See post 'Timeline' for change history
                    // Retrieved 2026-06-22, License - CC BY-SA 2.5

                    conn.Open();
                    new MySqlCommand($"CREATE DATABASE IF NOT EXISTS {DbName};", conn).ExecuteNonQuery();
                }

                // Declare all attribute to be store in the databased that is created
                using (var conn = new MySqlConnection(DbConn))
                {
                    conn.Open();
                    string sql = @"CREATE TABLE IF NOT EXISTS tasks (
                        id           INT AUTO_INCREMENT PRIMARY KEY,
                        title        VARCHAR(255) NOT NULL,
                        description  TEXT,
                        reminder     VARCHAR(255),
                        reminder_date DATE NULL,
                        status        VARCHAR(50) DEFAULT 'Pending',
                        created_at    TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                    );";
                    new MySqlCommand(sql, conn).ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        // Source - https://stackoverflow.com/a/62132487
        // Posted by nsx1luke, modified by community. See post 'Timeline' for change history
        // Retrieved 2026-06-22, License - CC BY-SA 4.0

        public static int AddTask(TaskAttribute task)  //Insert a new task 
        {
            using var conn = new MySqlConnection(DbConn);
            conn.Open();
            var cmd = new MySqlCommand(
                "INSERT INTO tasks (title, description, status) VALUES (@t, @d, 'Pending');", conn);
            cmd.Parameters.AddWithValue("@t", task.Title);
            cmd.Parameters.AddWithValue("@d", task.Description);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }

        //Update existing task  such as status and reminder
        public static void UpdateReminder(int id, string reminderText, DateTime? date)
        {
            using var conn = new MySqlConnection(DbConn);
            conn.Open();
            var cmd = new MySqlCommand("UPDATE tasks SET reminder = @r, reminder_date = @rd WHERE id = @id;", conn);
            cmd.Parameters.AddWithValue("@r", reminderText);
            cmd.Parameters.AddWithValue("@rd", date.HasValue ? (object)date.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // Source - https://stackoverflow.com/a/62132487
        // Posted by nsx1luke, modified by community. See post 'Timeline' for change history
        // Retrieved 2026-06-22, License - CC BY-SA 4.0
        public static List<TaskAttribute> GetAllTasks()  //Get all the task from the database
        {
            var list = new List <TaskAttribute>();
            using var conn = new MySqlConnection(DbConn);
            conn.Open();
            var cmd = new MySqlCommand("SELECT id, title, description, reminder, reminder_date, status FROM tasks ORDER BY id;", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new TaskAttribute
                {
                    Id = r.GetInt32(0),
                    Title = r.GetString(1),
                    Description = r.IsDBNull(2) ? "" : r.GetString(2),
                    Reminder = r.IsDBNull(3) ? "" : r.GetString(3),
                    ReminderDate = r.IsDBNull(4) ? (DateTime?)null : r.GetDateTime(4),
                    Status = r.IsDBNull(5) ? "Pending" : r.GetString(5),
                });
            }
            return list;
        }
        //Mark Task as complete in the database
        public static bool MarkComplete(int id)
        {
            using var conn = new MySqlConnection(DbConn);
            conn.Open();
            var cmd = new MySqlCommand("UPDATE tasks SET status = 'Completed' WHERE id =@id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        //Delete tak=sk from the database
        public static bool DeleteTask(int id)
        {
            using var conn = new MySqlConnection(DbConn);
            conn.Open();
            var cmd = new MySqlCommand("DELETE FROM tasks WHERE id =@id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }
        public static List<TaskAttribute> GetDueReminders()
        {
            var due = new List<TaskAttribute>();
            foreach (var t in GetAllTasks())
            {
                if(t.Status != "Completed" && t.ReminderDate.HasValue && t.ReminderDate.Value <= DateTime.Today)
                {
                    due.Add(t);
                }
            }
            return due;
        }
    }
}
