namespace QuoridorGUI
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
            waiting = new Panel();
            waitingText = new Label();
            exitButton = new Button();
            waiting.SuspendLayout();
            SuspendLayout();
            // 
            // waiting
            // 
            waiting.Controls.Add(waitingText);
            waiting.Location = new Point(90, 49);
            waiting.Name = "waiting";
            waiting.Size = new Size(636, 339);
            waiting.TabIndex = 0;
            // 
            // waitingText
            // 
            waitingText.AutoSize = true;
            waitingText.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            waitingText.Location = new Point(109, 128);
            waitingText.Name = "waitingText";
            waitingText.Size = new Size(411, 46);
            waitingText.TabIndex = 0;
            waitingText.Text = "Waiting For Players to join";
            // 
            // exitButton
            // 
            exitButton.Location = new Point(1102, 639);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(201, 85);
            exitButton.TabIndex = 1;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click_1;
            // 
            // Client
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1372, 870);
            Controls.Add(exitButton);
            Controls.Add(waiting);
            Name = "Client";
            Text = "Client";
            waiting.ResumeLayout(false);
            waiting.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel waiting;
        private Label waitingText;
        private Button exitButton;
    }
}