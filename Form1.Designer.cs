namespace CSBot_Part2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Logo = new Label();
            pnl1 = new Panel();
            chatBox = new RichTextBox();
            UserInput = new TextBox();
            Sendbxt = new Button();
            pnl1.SuspendLayout();
            SuspendLayout();
            // 
            // Logo
            // 
            Logo.AutoSize = true;
            Logo.BackColor = Color.FromArgb(45, 45, 48);
            Logo.Location = new Point(125, 46);
            Logo.Name = "Logo";
            Logo.Size = new Size(50, 20);
            Logo.TabIndex = 0;
            Logo.Text = "label1";
            // 
            // pnl1
            // 
            pnl1.AutoScroll = true;
            pnl1.Controls.Add(chatBox);
            pnl1.Location = new Point(26, 229);
            pnl1.Name = "pnl1";
            pnl1.Size = new Size(743, 339);
            pnl1.TabIndex = 1;
            // 
            // chatBox
            // 
            chatBox.BackColor = Color.FromArgb(60, 63, 65);
            chatBox.BorderStyle = BorderStyle.None;
            chatBox.Dock = DockStyle.Fill;
            chatBox.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chatBox.Location = new Point(0, 0);
            chatBox.Name = "chatBox";
            chatBox.ReadOnly = true;
            chatBox.ScrollBars = RichTextBoxScrollBars.Vertical;
            chatBox.Size = new Size(743, 339);
            chatBox.TabIndex = 0;
            chatBox.Text = "";
            // 
            // UserInput
            // 
            UserInput.Location = new Point(26, 610);
            UserInput.Multiline = true;
            UserInput.Name = "UserInput";
            UserInput.Size = new Size(615, 34);
            UserInput.TabIndex = 0;
            UserInput.TextChanged += UserInput_TextChanged;
            // 
            // Sendbxt
            // 
            Sendbxt.Location = new Point(663, 610);
            Sendbxt.Name = "Sendbxt";
            Sendbxt.Size = new Size(94, 34);
            Sendbxt.TabIndex = 2;
            Sendbxt.Text = "Send";
            Sendbxt.UseVisualStyleBackColor = true;
            Sendbxt.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(45, 45, 48);
            ClientSize = new Size(778, 678);
            Controls.Add(Sendbxt);
            Controls.Add(UserInput);
            Controls.Add(pnl1);
            Controls.Add(Logo);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            pnl1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Logo;
        private Panel pnl1;
        private TextBox UserInput;
        private Button Sendbxt;
        private RichTextBox chatBox;
    }
}
