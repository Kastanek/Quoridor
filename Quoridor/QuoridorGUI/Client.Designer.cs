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
            sitButton1 = new Button();
            playerName1 = new TextBox();
            lobby = new Panel();
            startGame = new Button();
            playerName4 = new TextBox();
            playerName3 = new TextBox();
            playerName2 = new TextBox();
            sitButton3 = new Button();
            sitButton2 = new Button();
            sitButton4 = new Button();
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
            exitButton.Location = new Point(1224, 747);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(201, 85);
            exitButton.TabIndex = 1;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click_1;
            // 
            // lobbyGame
            // 
            lobbyGame.Location = new Point(291, 155);
            lobbyGame.Name = "lobbyGame";
            lobbyGame.Size = new Size(459, 462);
            lobbyGame.TabIndex = 2;
            // 
            // sitButton1
            // 
            sitButton1.Location = new Point(53, 355);
            sitButton1.Name = "sitButton1";
            sitButton1.Size = new Size(177, 49);
            sitButton1.TabIndex = 3;
            sitButton1.Text = "Sit";
            sitButton1.UseVisualStyleBackColor = true;
            sitButton1.Click += sitButton1_Click;
            // 
            // playerName1
            // 
            playerName1.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            playerName1.Location = new Point(53, 410);
            playerName1.Name = "playerName1";
            playerName1.ReadOnly = true;
            playerName1.Size = new Size(177, 41);
            playerName1.TabIndex = 4;
            // 
            // lobby
            // 
            lobby.Controls.Add(startGame);
            lobby.Controls.Add(playerName4);
            lobby.Controls.Add(playerName3);
            lobby.Controls.Add(playerName2);
            lobby.Controls.Add(sitButton3);
            lobby.Controls.Add(sitButton2);
            lobby.Controls.Add(sitButton4);
            lobby.Controls.Add(lobbyGame);
            lobby.Controls.Add(playerName1);
            lobby.Controls.Add(sitButton1);
            lobby.Location = new Point(102, 12);
            lobby.Name = "lobby";
            lobby.Size = new Size(1079, 827);
            lobby.TabIndex = 5;
            // 
            // startGame
            // 
            startGame.Location = new Point(896, 741);
            startGame.Name = "startGame";
            startGame.Size = new Size(158, 58);
            startGame.TabIndex = 11;
            startGame.Text = "Start";
            startGame.UseVisualStyleBackColor = true;
            startGame.Visible = false;
            startGame.Click += startGame_Click;
            // 
            // playerName4
            // 
            playerName4.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            playerName4.Location = new Point(461, 752);
            playerName4.Name = "playerName4";
            playerName4.ReadOnly = true;
            playerName4.Size = new Size(177, 41);
            playerName4.TabIndex = 10;
            // 
            // playerName3
            // 
            playerName3.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            playerName3.Location = new Point(845, 391);
            playerName3.Name = "playerName3";
            playerName3.ReadOnly = true;
            playerName3.Size = new Size(177, 41);
            playerName3.TabIndex = 9;
            // 
            // playerName2
            // 
            playerName2.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            playerName2.Location = new Point(461, 67);
            playerName2.Name = "playerName2";
            playerName2.ReadOnly = true;
            playerName2.Size = new Size(177, 41);
            playerName2.TabIndex = 8;
            // 
            // sitButton3
            // 
            sitButton3.Location = new Point(845, 336);
            sitButton3.Name = "sitButton3";
            sitButton3.Size = new Size(177, 49);
            sitButton3.TabIndex = 7;
            sitButton3.Text = "Sit";
            sitButton3.UseVisualStyleBackColor = true;
            sitButton3.Click += sitButton3_Click;
            // 
            // sitButton2
            // 
            sitButton2.Location = new Point(461, 12);
            sitButton2.Name = "sitButton2";
            sitButton2.Size = new Size(177, 49);
            sitButton2.TabIndex = 6;
            sitButton2.Text = "Sit";
            sitButton2.UseVisualStyleBackColor = true;
            sitButton2.Click += sitButton2_Click;
            // 
            // sitButton4
            // 
            sitButton4.Location = new Point(461, 697);
            sitButton4.Name = "sitButton4";
            sitButton4.Size = new Size(177, 49);
            sitButton4.TabIndex = 5;
            sitButton4.Text = "Sit";
            sitButton4.UseVisualStyleBackColor = true;
            sitButton4.Click += sitButton4_Click;
            // 
            // gamePanelWrapper
            // 
            gamePanelWrapper.Controls.Add(player1);
            gamePanelWrapper.Controls.Add(player2);
            gamePanelWrapper.Controls.Add(player3);
            gamePanelWrapper.Controls.Add(player4);
            gamePanelWrapper.Controls.Add(onTurnTextBox);
            gamePanelWrapper.Controls.Add(gamePanel);
            gamePanelWrapper.Controls.Add(playerTurn);
            gamePanelWrapper.Location = new Point(102, 37);
            gamePanelWrapper.Name = "gamePanelWrapper";
            gamePanelWrapper.Size = new Size(1417, 821);
            gamePanelWrapper.TabIndex = 6;
            // 
            // player1
            // 
            player1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            player1.Location = new Point(1038, 243);
            player1.Name = "player1";
            player1.ReadOnly = true;
            player1.Size = new Size(364, 47);
            player1.TabIndex = 6;
            player1.Visible = false;
            // 
            // player2
            // 
            player2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            player2.Location = new Point(1038, 311);
            player2.Name = "player2";
            player2.ReadOnly = true;
            player2.Size = new Size(364, 47);
            player2.TabIndex = 5;
            player2.Visible = false;
            // 
            // player3
            // 
            player3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            player3.Location = new Point(1038, 379);
            player3.Name = "player3";
            player3.ReadOnly = true;
            player3.Size = new Size(364, 47);
            player3.TabIndex = 4;
            player3.Visible = false;
            // 
            // player4
            // 
            player4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            player4.Location = new Point(1038, 443);
            player4.Name = "player4";
            player4.ReadOnly = true;
            player4.Size = new Size(364, 47);
            player4.TabIndex = 3;
            player4.Visible = false;
            // 
            // onTurnTextBox
            // 
            onTurnTextBox.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            onTurnTextBox.Location = new Point(1038, 73);
            onTurnTextBox.Name = "onTurnTextBox";
            onTurnTextBox.ReadOnly = true;
            onTurnTextBox.Size = new Size(240, 47);
            onTurnTextBox.TabIndex = 2;
            // 
            // gamePanel
            // 
            gamePanel.Location = new Point(105, 4);
            gamePanel.Name = "gamePanel";
            gamePanel.Size = new Size(927, 801);
            gamePanel.TabIndex = 1;
            // 
            // playerTurn
            // 
            playerTurn.AutoSize = true;
            playerTurn.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            playerTurn.Location = new Point(1038, 24);
            playerTurn.Name = "playerTurn";
            playerTurn.Size = new Size(149, 46);
            playerTurn.TabIndex = 0;
            playerTurn.Text = "On Turn:";
            // 
            // Client
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1531, 870);
            Controls.Add(gamePanelWrapper);
            Controls.Add(lobby);
            Controls.Add(exitButton);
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
        private Button sitButton1;
        private TextBox playerName1;
        private Panel lobby;
        private TextBox playerName4;
        private TextBox playerName3;
        private TextBox playerName2;
        private Button sitButton3;
        private Button sitButton2;
        private Button sitButton4;
        private Button startGame;
        private Panel gamePanelWrapper;
        private Label playerTurn;
        private Panel gamePanel;
        private TextBox player1;
        private TextBox player2;
        private TextBox player3;
        private TextBox player4;
        private TextBox onTurnTextBox;
    }
}