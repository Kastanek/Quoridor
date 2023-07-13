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
            nameLabel = new Label();
            nameText = new TextBox();
            joinGame = new Button();
            startPanel = new Panel();
            numericUpDown2 = new NumericUpDown();
            startServer = new Button();
            numericUpDown1 = new NumericUpDown();
            ExitButton = new Button();
            MenuPanel.SuspendLayout();
            join.SuspendLayout();
            startPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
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
            join.Controls.Add(nameLabel);
            join.Controls.Add(nameText);
            join.Controls.Add(joinGame);
            join.Location = new Point(127, 99);
            join.Name = "join";
            join.Size = new Size(1121, 598);
            join.TabIndex = 4;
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
            nameText.Size = new Size(165, 41);
            nameText.TabIndex = 2;
            // 
            // joinGame
            // 
            joinGame.Location = new Point(442, 304);
            joinGame.Name = "joinGame";
            joinGame.Size = new Size(133, 51);
            joinGame.TabIndex = 1;
            joinGame.Text = "Join";
            joinGame.UseVisualStyleBackColor = true;
            joinGame.Click += joinGame_Click;
            // 
            // startPanel
            // 
            startPanel.Controls.Add(numericUpDown2);
            startPanel.Controls.Add(startServer);
            startPanel.Controls.Add(numericUpDown1);
            startPanel.Location = new Point(127, 99);
            startPanel.Margin = new Padding(3, 4, 3, 4);
            startPanel.Name = "startPanel";
            startPanel.Size = new Size(1127, 604);
            startPanel.TabIndex = 3;
            startPanel.Visible = false;
            // 
            // numericUpDown2
            // 
            numericUpDown2.Location = new Point(407, 307);
            numericUpDown2.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            numericUpDown2.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(190, 27);
            numericUpDown2.TabIndex = 5;
            numericUpDown2.Value = new decimal(new int[] { 2, 0, 0, 0 });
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
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(406, 257);
            numericUpDown1.Margin = new Padding(3, 4, 3, 4);
            numericUpDown1.Maximum = new decimal(new int[] { 65536, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(193, 27);
            numericUpDown1.TabIndex = 2;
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
            startPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button StartButton;
        private Button JoinButton;
        private Panel MenuPanel;
        private Button ExitButton;
        private NumericUpDown numericUpDown1;
        private Panel startPanel;
        private Button startServer;
        private NumericUpDown numericUpDown2;
        private Panel join;
        private Label nameLabel;
        private TextBox nameText;
        private Button joinGame;
    }
}