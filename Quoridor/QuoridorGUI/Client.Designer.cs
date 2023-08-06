namespace QuoridorClient
{
    partial class Client
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            exitButton = new Button();
            lobbyGame = new Panel();
            sitWest = new Button();
            playerWest = new TextBox();
            lobby = new Panel();
            chatText = new TextBox();
            chatButton = new Button();
            chat = new TextBox();
            startGame = new Button();
            playerSouth = new TextBox();
            playerEast = new TextBox();
            playerNorth = new TextBox();
            sitEast = new Button();
            sitNorth = new Button();
            sitSouth = new Button();
            gamePanelWrapper = new Panel();
            player1 = new TextBox();
            player2 = new TextBox();
            player3 = new TextBox();
            player4 = new TextBox();
            onTurnTextBox = new TextBox();
            gamePanel = new Panel();
            playerTurn = new Label();
            lobby.SuspendLayout();
            gamePanelWrapper.SuspendLayout();
            SuspendLayout();
            // 
            // exitButton
            // 
            exitButton.Location = new Point(1356, 846);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(201, 85);
            exitButton.TabIndex = 1;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click_1;
            // 
            // lobbyGame
            // 
            lobbyGame.Location = new Point(237, 224);
            lobbyGame.Name = "lobbyGame";
            lobbyGame.Size = new Size(523, 529);
            lobbyGame.TabIndex = 2;
            // 
            // sitWest
            // 
            sitWest.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            sitWest.Location = new Point(24, 405);
            sitWest.Name = "sitWest";
            sitWest.Size = new Size(190, 64);
            sitWest.TabIndex = 3;
            sitWest.Text = "Sit";
            sitWest.UseVisualStyleBackColor = true;
            sitWest.Click += sitWest_Click;
            // 
            // playerWest
            // 
            playerWest.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            playerWest.Location = new Point(24, 500);
            playerWest.Name = "playerWest";
            playerWest.ReadOnly = true;
            playerWest.Size = new Size(190, 63);
            playerWest.TabIndex = 4;
            // 
            // lobby
            // 
            lobby.Controls.Add(chatText);
            lobby.Controls.Add(chatButton);
            lobby.Controls.Add(chat);
            lobby.Controls.Add(startGame);
            lobby.Controls.Add(playerSouth);
            lobby.Controls.Add(playerEast);
            lobby.Controls.Add(playerNorth);
            lobby.Controls.Add(sitEast);
            lobby.Controls.Add(sitNorth);
            lobby.Controls.Add(sitSouth);
            lobby.Controls.Add(lobbyGame);
            lobby.Controls.Add(playerWest);
            lobby.Controls.Add(sitWest);
            lobby.Location = new Point(35, 16);
            lobby.Name = "lobby";
            lobby.Size = new Size(1566, 969);
            lobby.TabIndex = 5;
            // 
            // chatText
            // 
            chatText.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            chatText.Location = new Point(1068, 773);
            chatText.MaxLength = 128;
            chatText.Name = "chatText";
            chatText.Size = new Size(474, 63);
            chatText.TabIndex = 14;
            // 
            // chatButton
            // 
            chatButton.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            chatButton.Location = new Point(1068, 857);
            chatButton.Name = "chatButton";
            chatButton.Size = new Size(474, 63);
            chatButton.TabIndex = 13;
            chatButton.Text = "Chat!";
            chatButton.UseVisualStyleBackColor = true;
            chatButton.Click += chatButton_Click;
            // 
            // chat
            // 
            chat.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            chat.Location = new Point(1068, 56);
            chat.Multiline = true;
            chat.Name = "chat";
            chat.ReadOnly = true;
            chat.Size = new Size(474, 697);
            chat.TabIndex = 12;
            // 
            // startGame
            // 
            startGame.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            startGame.Location = new Point(782, 857);
            startGame.Name = "startGame";
            startGame.Size = new Size(194, 63);
            startGame.TabIndex = 11;
            startGame.Text = "Start";
            startGame.UseVisualStyleBackColor = true;
            startGame.Visible = false;
            startGame.Click += startGame_Click;
            // 
            // playerSouth
            // 
            playerSouth.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            playerSouth.Location = new Point(403, 857);
            playerSouth.Name = "playerSouth";
            playerSouth.ReadOnly = true;
            playerSouth.Size = new Size(191, 63);
            playerSouth.TabIndex = 10;
            // 
            // playerEast
            // 
            playerEast.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            playerEast.Location = new Point(782, 500);
            playerEast.Name = "playerEast";
            playerEast.ReadOnly = true;
            playerEast.Size = new Size(194, 63);
            playerEast.TabIndex = 9;
            // 
            // playerNorth
            // 
            playerNorth.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            playerNorth.Location = new Point(403, 139);
            playerNorth.Name = "playerNorth";
            playerNorth.ReadOnly = true;
            playerNorth.Size = new Size(191, 63);
            playerNorth.TabIndex = 8;
            // 
            // sitEast
            // 
            sitEast.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            sitEast.Location = new Point(782, 405);
            sitEast.Name = "sitEast";
            sitEast.Size = new Size(194, 64);
            sitEast.TabIndex = 7;
            sitEast.Text = "Sit";
            sitEast.UseVisualStyleBackColor = true;
            sitEast.Click += sitEast_Click;
            // 
            // sitNorth
            // 
            sitNorth.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            sitNorth.Location = new Point(403, 56);
            sitNorth.Name = "sitNorth";
            sitNorth.Size = new Size(191, 60);
            sitNorth.TabIndex = 6;
            sitNorth.Text = "Sit";
            sitNorth.UseVisualStyleBackColor = true;
            sitNorth.Click += sitNorth_Click;
            // 
            // sitSouth
            // 
            sitSouth.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            sitSouth.Location = new Point(403, 773);
            sitSouth.Name = "sitSouth";
            sitSouth.Size = new Size(191, 61);
            sitSouth.TabIndex = 5;
            sitSouth.Text = "Sit";
            sitSouth.UseVisualStyleBackColor = true;
            sitSouth.Click += sitSouth_Click;
            // 
            // gamePanelWrapper
            // 
            gamePanelWrapper.Controls.Add(player1);
            gamePanelWrapper.Controls.Add(player2);
            gamePanelWrapper.Controls.Add(exitButton);
            gamePanelWrapper.Controls.Add(player3);
            gamePanelWrapper.Controls.Add(player4);
            gamePanelWrapper.Controls.Add(onTurnTextBox);
            gamePanelWrapper.Controls.Add(gamePanel);
            gamePanelWrapper.Controls.Add(playerTurn);
            gamePanelWrapper.Cursor = Cursors.IBeam;
            gamePanelWrapper.Location = new Point(35, 33);
            gamePanelWrapper.Name = "gamePanelWrapper";
            gamePanelWrapper.Size = new Size(1583, 955);
            gamePanelWrapper.TabIndex = 6;
            // 
            // player1
            // 
            player1.BorderStyle = BorderStyle.None;
            player1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            player1.Location = new Point(615, 874);
            player1.Name = "player1";
            player1.ReadOnly = true;
            player1.Size = new Size(364, 40);
            player1.TabIndex = 6;
            player1.Visible = false;
            // 
            // player2
            // 
            player2.BorderStyle = BorderStyle.None;
            player2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            player2.Location = new Point(20, 431);
            player2.Name = "player2";
            player2.ReadOnly = true;
            player2.Size = new Size(364, 40);
            player2.TabIndex = 5;
            player2.Visible = false;
            // 
            // player3
            // 
            player3.BorderStyle = BorderStyle.None;
            player3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            player3.Location = new Point(615, 21);
            player3.Name = "player3";
            player3.ReadOnly = true;
            player3.Size = new Size(364, 40);
            player3.TabIndex = 4;
            player3.Visible = false;
            // 
            // player4
            // 
            player4.BorderStyle = BorderStyle.None;
            player4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            player4.Location = new Point(1178, 413);
            player4.Name = "player4";
            player4.ReadOnly = true;
            player4.Size = new Size(364, 40);
            player4.TabIndex = 3;
            player4.Visible = false;
            // 
            // onTurnTextBox
            // 
            onTurnTextBox.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            onTurnTextBox.Location = new Point(1211, 84);
            onTurnTextBox.Name = "onTurnTextBox";
            onTurnTextBox.ReadOnly = true;
            onTurnTextBox.Size = new Size(240, 47);
            onTurnTextBox.TabIndex = 2;
            // 
            // gamePanel
            // 
            gamePanel.BackColor = Color.Beige;
            gamePanel.Location = new Point(404, 84);
            gamePanel.Name = "gamePanel";
            gamePanel.Size = new Size(750, 750);
            gamePanel.TabIndex = 1;
            // 
            // playerTurn
            // 
            playerTurn.AutoSize = true;
            playerTurn.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            playerTurn.Location = new Point(1253, 24);
            playerTurn.Name = "playerTurn";
            playerTurn.Size = new Size(149, 46);
            playerTurn.TabIndex = 0;
            playerTurn.Text = "On Turn:";
            // 
            // Client
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1640, 1003);
            Controls.Add(lobby);
            Controls.Add(gamePanelWrapper);
            Name = "Client";
            Text = "QuoridorClient";
            lobby.ResumeLayout(false);
            lobby.PerformLayout();
            gamePanelWrapper.ResumeLayout(false);
            gamePanelWrapper.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button exitButton;
        private Panel lobbyGame;
        private Button sitWest;
        private TextBox playerWest;
        private Panel lobby;
        private TextBox playerSouth;
        private TextBox playerEast;
        private TextBox playerNorth;
        private Button sitEast;
        private Button sitNorth;
        private Button sitSouth;
        private Button startGame;
        private Panel gamePanelWrapper;
        private Label playerTurn;
        private Panel gamePanel;
        private TextBox player1;
        private TextBox player2;
        private TextBox player3;
        private TextBox player4;
        private TextBox onTurnTextBox;
        private TextBox chat;
        private TextBox chatText;
        private Button chatButton;
    }
}