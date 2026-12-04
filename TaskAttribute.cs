using System;
using System.Collections.Generic;
using System.Text;

namespace CSBot_Part2
{
    internal class TaskAttribute
    {
        //Declaring all task attribute to be stored in the database
        public int Id {  get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Reminder { get; set; } = "";
        public DateTime? ReminderDate { get; set; }
        public string Status { get; set; } = "Pending";
    }
}
