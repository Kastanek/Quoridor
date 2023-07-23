namespace QuoridorClient
{
    partial class MenuForm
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
            StartButton = new Button();
            JoinButton = new Button();
            MenuPanel = new Panel();
            join = new Panel();
            clientPortNumeric = new NumericUpDown();
            startPanel = new Panel();
            adminName = new TextBox();
            startServer = new Button();
            serverPortNumeric = new NumericUpDown();
            nameLabel = new Label();
            nameText = new TextBox();
            joinGame = new Button();
            ExitButton = new Button();
            MenuPanel.SuspendLayout();
            join.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)clientPortNumeric).BeginInit();
            startPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)serverPortNumeric).BeginInit();
            SuspendLayout();
            // 
            // StartButton
            // 
            StartButton.Location = new Point(100, 469);
            StartButton.Margin = new Padding(3, 4, 3, 4);
            StartButton.Name = "StartButton";
            StartButton.Size = new Size(190, 92);
            StartButton.TabIndex = 0;
            StartButton.Text = "Start Game";
            StartButton.UseVisualStyleBackColor = true;
            StartButton.Click += StartButton_Click;
            // 
            // JoinButton
            // 
            JoinButton.Location = new Point(839, 469);
            JoinButton.Margin = new Padding(3, 4, 3, 4);
            JoinButton.Name = "JoinButton";
            JoinButton.Size = new Size(199, 103);
            JoinButton.TabIndex = 1;
            JoinButton.Text = "Join Game";
            JoinButton.UseVisualStyleBackColor = true;
            JoinButton.Click += JoinButton_Click;
            // 
            // MenuPanel
            // 
            MenuPanel.Controls.Add(StartButton);
            MenuPanel.Controls.Add(JoinButton);
            MenuPanel.Location = new Point(127, 99);
            MenuPanel.Margin = new Padding(3, 4, 3, 4);
            MenuPanel.Name = "MenuPanel";
            MenuPanel.Size = new Size(1127, 604);
            MenuPanel.TabIndex = 2;
            MenuPanel.Visible = false;
            // 
            // join
            // 
            join.Controls.Add(clientPortNumeric);
            join.Controls.Add(nameLabel);
            join.Controls.Add(nameText);
            join.Controls.Add(joinGame);
            join.Location = new Point(127, 99);
            join.Name = "join";
            join.Size = new Size(1121, 598);
            join.TabIndex = 4;
            // 
            // clientPortNumeric
            // 
            clientPortNumeric.Location = new Point(429, 315);
            clientPortNumeric.Margin = new Padding(3, 4, 3, 4);
            clientPortNumeric.Maximum = new decimal(new int[] { 65536, 0, 0, 0 });
            clientPortNumeric.Name = "clientPortNumeric";
            clientPortNumeric.Size = new Size(193, 27);
            clientPortNumeric.TabIndex = 4;
            clientPortNumeric.Value = new decimal(new int[] { 1234, 0, 0, 0 });
            // 
            // startPanel
            // 
            startPanel.Controls.Add(adminName);
            startPanel.Controls.Add(startServer);
            startPanel.Controls.Add(serverPortNumeric);
            startPanel.Location = new Point(143, 67);
            startPanel.Margin = new Padding(3, 4, 3, 4);
            startPanel.Name = "startPanel";
            startPanel.Size = new Size(1127, 604);
            startPanel.TabIndex = 3;
            startPanel.Visible = false;
            // 
            // adminName
            // 
            adminName.BorderStyle = BorderStyle.FixedSingle;
            adminName.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            adminName.Location = new Point(406, 300);
            adminName.MaxLength = 8;
            adminName.Name = "adminName";
            adminName.Size = new Size(193, 41);
            adminName.TabIndex = 5;
            // 
            // startServer
            // 
            startServer.Location = new Point(402, 360);
            startServer.Margin = new Padding(3, 4, 3, 4);
            startServer.Name = "startServer";
            startServer.Size = new Size(197, 69);
            startServer.TabIndex = 3;
            startServer.Text = "Start Server";
            startServer.UseVisualStyleBackColor = true;
            startServer.Click += startServer_Click;
            // 
            // serverPortNumeric
            // 
            serverPortNumeric.Location = new Point(406, 245);
            serverPortNumeric.Margin = new Padding(3, 4, 3, 4);
            serverPortNumeric.Maximum = new decimal(new int[] { 65536, 0, 0, 0 });
            serverPortNumeric.Name = "serverPortNumeric";
            serverPortNumeric.Size = new Size(193, 27);
            serverPortNumeric.TabIndex = 2;
            serverPortNumeric.Value = new decimal(new int[] { 1234, 0, 0, 0 });
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            nameLabel.Location = new Point(461, 207);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(82, 35);
            nameLabel.TabIndex = 3;
            nameLabel.Text = "Name";
            // 
            // nameText
            // 
            nameText.BorderStyle = BorderStyle.FixedSingle;
            nameText.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            nameText.Location = new Point(429, 254);
            nameText.Name = "nameText";
            nameText.Size = new Size(193, 41);
            nameText.TabIndex = 2;
            // 
            // joinGame
            // 
            joinGame.Location = new Point(452, 366);
            joinGame.Name = "joinGame";
            joinGame.Size = new Size(133, 51);
            joinGame.TabIndex = 1;
            joinGame.Text = "Join";
            joinGame.UseVisualStyleBackColor = true;
            joinGame.Click += joinGame_Click;
            // 
            // ExitButton
            // 
            ExitButton.BackgroundImageLayout = ImageLayout.None;
            ExitButton.FlatAppearance.BorderSize = 0;
            ExitButton.Location = new Point(1135, 725);
            ExitButton.Margin = new Padding(3, 4, 3, 4);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(122, 69);
            ExitButton.TabIndex = 3;
            ExitButton.Text = "Exit";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += ExitButton_Click;
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1317, 824);
            Controls.Add(join);
            Controls.Add(startPanel);
            Controls.Add(MenuPanel);
            Controls.Add(ExitButton);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MenuForm";
            Text = "c ";
            MenuPanel.ResumeLayout(false);
            join.ResumeLayout(false);
            join.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)clientPortNumeric).EndInit();
            startPanel.ResumeLayout(false);
            startPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)serverPortNumeric).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button StartButton;
        private Button JoinButton;
        private Panel MenuPanel;
        private Button ExitButton;
        private NumericUpDown serverPortNumeric;
        private Panel startPanel;
        private Button startServer;
        private Panel join;
        private Label nameLabel;
        private TextBox nameText;
        private Button joinGame;
        private TextBox adminName;
        private NumericUpDown clientPortNumeric;
    }
}