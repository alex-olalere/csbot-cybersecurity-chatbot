namespace CSBot_Part2
{
    public partial class Form1 : Form
    {
        private int Vposition = 10; //vertical position of the user and bot label;
        string Input;


        public Form1()
        {
            InitializeComponent();
            ApplyTheme();
            this.Shown += Form1_Shown;
            VoicePlayer.AudioGreeting();
        }

        
        private readonly Color PanelBg = Color.FromArgb(32, 35, 44);     // input field
        private readonly Color Accent = Color.FromArgb(34, 211, 238);    // cyan (logo colour)
        private readonly Color BodyText = Color.FromArgb(200, 204, 212); // soft light grey
        private readonly Color DarkInk = Color.FromArgb(8, 50, 58);      // text on the cyan button

        private void ApplyTheme()
        { 
            chatBox.ForeColor = BodyText;
            chatBox.BorderStyle = BorderStyle.None;
            chatBox.Font = new Font("Consolas", 10.5f);

            UserInput.BackColor = PanelBg;
            UserInput.ForeColor = Color.FromArgb(229, 231, 235);
            UserInput.BorderStyle = BorderStyle.FixedSingle;
            UserInput.Font = new Font("Consolas", 11f);

            
            Sendbxt.BackColor = Accent;
            Sendbxt.ForeColor = DarkInk;
            Sendbxt.FlatAppearance.BorderSize = 0;
            Sendbxt.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            Sendbxt.Cursor = Cursors.Hand;
            
        }


        private void Form1_Shown(object sender, EventArgs e)
        {
            ASCIILogo L1 = new ASCIILogo();
            Logo.Font = new Font("Consolas", 9);
            Logo.Text = L1.DisplayLogo();
            Logo.ForeColor = Color.Cyan;
            Logo.Refresh();

            //part 3
            bool dbReady = DbManager.Initialize(out string dbError);
            if(!dbReady)
            {
                AddMessage("Bot", "Warning: I couldn't connect to the MySQL database, so the " + "Task Assistant won't be able to save your tasks for this session.");
                AddMessage("Bot", "Details: " + dbError);
                ActivityLog.Log("Database connection failed: " + dbError);
            }
            else
            {
                ActivityLog.Log("Database connected and ready.");
                string dueReminders = TaskAssistant.CheckReminders();
                if (!string.IsNullOrWhiteSpace(dueReminders))
                {
                    AddMessage("Bot", dueReminders);
                    ActivityLog.Log("Displayed due reminders on startup.");
                }
            }
            AddMessage("Bot", "What is your name");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Input = UserInput.Text;

            AddMessage("User", Input);

            if (string.Equals(Input, "Quit", StringComparison.OrdinalIgnoreCase))
            {
                AddMessage("Bot", $"Bye {Memory.userName}! Stay safe online.");
                Application.Exit();
                return;
            }


            AddMessage("Bot", BotLaucher.ProcessInput(Input));

            UserInput.Clear();

        }
        private void AddMessage(string sender, string message)
        {
            chatBox.SelectionColor = sender == "bot" ? Color.Cyan : Color.Orange;
            chatBox.SelectionColor = sender == "User" ? Color.LightGray : Color.Cyan;

            chatBox.SelectionStart = chatBox.TextLength;
            chatBox.SelectionFont = new Font("Consolas", 10, FontStyle.Bold);

            chatBox.AppendText(sender + ": ");

            chatBox.SelectionFont = new Font("Consolas", 10, FontStyle.Regular);
            chatBox.AppendText(message + Environment.NewLine);

            chatBox.ScrollToCaret();


        }

        private void UserInput_TextChanged(object sender, EventArgs e)
        {
            Input = UserInput.Text;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }

} 
