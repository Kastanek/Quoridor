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
            quoridorLabel = new Label();
            startPanel = new Panel();
            serverAddressTextBox = new TextBox();
            clientAddress = new Label();
            nameLabelStart = new Label();
            portLabelStart = new Label();
            adminName = new TextBox();
            startServer = new Button();
            serverPortNumeric = new NumericUpDown();
            join = new Panel();
            addressTextBox = new TextBox();
            addressLabel = new Label();
            portLabel = new Label();
            clientPortNumeric = new NumericUpDown();
            nameLabel = new Label();
            nameText = new TextBox();
            joinGame = new Button();
            ExitButton = new Button();
            backButton = new Button();
            MenuPanel.SuspendLayout();
            startPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)serverPortNumeric).BeginInit();
            join.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)clientPortNumeric).BeginInit();
            SuspendLayout();
            // 
            // StartButton
            // 
            StartButton.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            StartButton.Location = new Point(218, 509);
            StartButton.Margin = new Padding(3, 4, 3, 4);
            StartButton.Name = "StartButton";
            StartButton.Size = new Size(285, 92);
            StartButton.TabIndex = 0;
            StartButton.Text = "Start Game";
            StartButton.UseVisualStyleBackColor = true;
            StartButton.Click += StartButtonClick;
            // 
            // JoinButton
            // 
            JoinButton.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            JoinButton.Location = new Point(820, 509);
            JoinButton.Margin = new Padding(3, 4, 3, 4);
            JoinButton.Name = "JoinButton";
            JoinButton.Size = new Size(286, 92);
            JoinButton.TabIndex = 1;
            JoinButton.Text = "Join Game";
            JoinButton.UseVisualStyleBackColor = true;
            JoinButton.Click += JoinButtonClick;
            // 
            // MenuPanel
            // 
            MenuPanel.Anchor = AnchorStyles.None;
            MenuPanel.Controls.Add(quoridorLabel);
            MenuPanel.Controls.Add(StartButton);
            MenuPanel.Controls.Add(JoinButton);
            MenuPanel.Location = new Point(100, 30);
            MenuPanel.Margin = new Padding(3, 4, 3, 4);
            MenuPanel.Name = "MenuPanel";
            MenuPanel.Size = new Size(1280, 720);
            MenuPanel.TabIndex = 2;
            MenuPanel.Visible = false;
            // 
            // quoridorLabel
            // 
            quoridorLabel.AutoSize = true;
            quoridorLabel.Font = new Font("Segoe UI", 100F, FontStyle.Regular, GraphicsUnit.Point);
            quoridorLabel.Location = new Point(284, 184);
            quoridorLabel.Name = "quoridorLabel";
            quoridorLabel.Size = new Size(764, 221);
            quoridorLabel.TabIndex = 2;
            quoridorLabel.Text = "Quoridor";
            // 
            // startPanel
            // 
            startPanel.Anchor = AnchorStyles.None;
            startPanel.Controls.Add(serverAddressTextBox);
            startPanel.Controls.Add(clientAddress);
            startPanel.Controls.Add(nameLabelStart);
            startPanel.Controls.Add(portLabelStart);
            startPanel.Controls.Add(adminName);
            startPanel.Controls.Add(startServer);
            startPanel.Controls.Add(serverPortNumeric);
            startPanel.Location = new Point(100, 26);
            startPanel.Margin = new Padding(3, 4, 3, 4);
            startPanel.Name = "startPanel";
            startPanel.Size = new Size(1280, 720);
            startPanel.TabIndex = 3;
            startPanel.Visible = false;
            // 
            // serverAddressTextBox
            // 
            serverAddressTextBox.BorderStyle = BorderStyle.FixedSingle;
            serverAddressTextBox.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            serverAddressTextBox.Location = new Point(605, 188);
            serverAddressTextBox.MaxLength = 32;
            serverAddressTextBox.Name = "serverAddressTextBox";
            serverAddressTextBox.Size = new Size(304, 63);
            serverAddressTextBox.TabIndex = 8;
            // 
            // clientAddress
            // 
            clientAddress.AutoSize = true;
            clientAddress.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            clientAddress.Location = new Point(375, 194);
            clientAddress.Name = "clientAddress";
            clientAddress.Size = new Size(184, 57);
            clientAddress.TabIndex = 7;
            clientAddress.Text = "Address:";
            // 
            // nameLabelStart
            // 
            nameLabelStart.AutoSize = true;
            nameLabelStart.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            nameLabelStart.Location = new Point(415, 401);
            nameLabelStart.Name = "nameLabelStart";
            nameLabelStart.Size = new Size(144, 57);
            nameLabelStart.TabIndex = 6;
            nameLabelStart.Text = "Name:";
            // 
            // portLabelStart
            // 
            portLabelStart.AutoSize = true;
            portLabelStart.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            portLabelStart.Location = new Point(449, 294);
            portLabelStart.Name = "portLabelStart";
            portLabelStart.Size = new Size(110, 57);
            portLabelStart.TabIndex = 6;
            portLabelStart.Text = "Port:";
            // 
            // adminName
            // 
            adminName.BorderStyle = BorderStyle.FixedSingle;
            adminName.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            adminName.Location = new Point(605, 395);
            adminName.MaxLength = 8;
            adminName.Name = "adminName";
            adminName.Size = new Size(288, 63);
            adminName.TabIndex = 5;
            // 
            // startServer
            // 
            startServer.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            startServer.Location = new Point(483, 513);
            startServer.Margin = new Padding(3, 4, 3, 4);
            startServer.Name = "startServer";
            startServer.Size = new Size(273, 69);
            startServer.TabIndex = 3;
            startServer.Text = "Start Server";
            startServer.UseVisualStyleBackColor = true;
            startServer.Click += StartServerClick;
            // 
            // serverPortNumeric
            // 
            serverPortNumeric.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            serverPortNumeric.Location = new Point(605, 288);
            serverPortNumeric.Margin = new Padding(3, 4, 3, 4);
            serverPortNumeric.Maximum = new decimal(new int[] { 65536, 0, 0, 0 });
            serverPortNumeric.Name = "serverPortNumeric";
            serverPortNumeric.Size = new Size(288, 63);
            serverPortNumeric.TabIndex = 2;
            serverPortNumeric.Value = new decimal(new int[] { 1234, 0, 0, 0 });
            // 
            // join
            // 
            join.Anchor = AnchorStyles.None;
            join.Controls.Add(addressTextBox);
            join.Controls.Add(addressLabel);
            join.Controls.Add(portLabel);
            join.Controls.Add(clientPortNumeric);
            join.Controls.Add(nameLabel);
            join.Controls.Add(nameText);
            join.Controls.Add(joinGame);
            join.Location = new Point(100, 26);
            join.Name = "join";
            join.Size = new Size(1280, 720);
            join.TabIndex = 4;
            // 
            // addressTextBox
            // 
            addressTextBox.BorderStyle = BorderStyle.FixedSingle;
            addressTextBox.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            addressTextBox.Location = new Point(618, 135);
            addressTextBox.MaxLength = 32;
            addressTextBox.Name = "addressTextBox";
            addressTextBox.Size = new Size(304, 63);
            addressTextBox.TabIndex = 7;
            // 
            // addressLabel
            // 
            addressLabel.AutoSize = true;
            addressLabel.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            addressLabel.Location = new Point(387, 143);
            addressLabel.Name = "addressLabel";
            addressLabel.Size = new Size(184, 57);
            addressLabel.TabIndex = 6;
            addressLabel.Text = "Address:";
            // 
            // portLabel
            // 
            portLabel.AutoSize = true;
            portLabel.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            portLabel.Location = new Point(461, 231);
            portLabel.Name = "portLabel";
            portLabel.Size = new Size(110, 57);
            portLabel.TabIndex = 5;
            portLabel.Text = "Port:";
            // 
            // clientPortNumeric
            // 
            clientPortNumeric.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            clientPortNumeric.Location = new Point(618, 229);
            clientPortNumeric.Margin = new Padding(3, 4, 3, 4);
            clientPortNumeric.Maximum = new decimal(new int[] { 65536, 0, 0, 0 });
            clientPortNumeric.Name = "clientPortNumeric";
            clientPortNumeric.Size = new Size(304, 63);
            clientPortNumeric.TabIndex = 4;
            clientPortNumeric.Value = new decimal(new int[] { 1234, 0, 0, 0 });
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            nameLabel.Location = new Point(427, 328);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(144, 57);
            nameLabel.TabIndex = 3;
            nameLabel.Text = "Name:";
            // 
            // nameText
            // 
            nameText.BorderStyle = BorderStyle.FixedSingle;
            nameText.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            nameText.Location = new Point(618, 326);
            nameText.MaxLength = 8;
            nameText.Name = "nameText";
            nameText.Size = new Size(304, 63);
            nameText.TabIndex = 2;
            // 
            // joinGame
            // 
            joinGame.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            joinGame.Location = new Point(483, 478);
            joinGame.Name = "joinGame";
            joinGame.Size = new Size(339, 76);
            joinGame.TabIndex = 1;
            joinGame.Text = "Join";
            joinGame.UseVisualStyleBackColor = true;
            joinGame.Click += JoinServerClick;
            // 
            // ExitButton
            // 
            ExitButton.BackgroundImageLayout = ImageLayout.None;
            ExitButton.FlatAppearance.BorderSize = 0;
            ExitButton.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            ExitButton.Location = new Point(1183, 784);
            ExitButton.Margin = new Padding(3, 4, 3, 4);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(171, 69);
            ExitButton.TabIndex = 3;
            ExitButton.Text = "Exit";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += ExitButtonClick;
            // 
            // backButton
            // 
            backButton.BackgroundImageLayout = ImageLayout.None;
            backButton.FlatAppearance.BorderSize = 0;
            backButton.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            backButton.Location = new Point(74, 784);
            backButton.Margin = new Padding(3, 4, 3, 4);
            backButton.Name = "backButton";
            backButton.Size = new Size(174, 69);
            backButton.TabIndex = 5;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = true;
            backButton.Click += BackButtonClick;
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1472, 875);
            Controls.Add(backButton);
            Controls.Add(startPanel);
            Controls.Add(MenuPanel);
            Controls.Add(join);
            Controls.Add(ExitButton);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MenuForm";
            Text = "Common";
            MenuPanel.ResumeLayout(false);
            MenuPanel.PerformLayout();
            startPanel.ResumeLayout(false);
            startPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)serverPortNumeric).EndInit();
            join.ResumeLayout(false);
            join.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)clientPortNumeric).EndInit();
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
        private Label portLabel;
        private Button backButton;
        private Label quoridorLabel;
        private Label nameLabelStart;
        private Label portLabelStart;
        private TextBox addressTextBox;
        private Label addressLabel;
        private TextBox serverAddressTextBox;
        private Label clientAddress;
    }
}