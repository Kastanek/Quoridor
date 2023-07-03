using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using Quoridor;
using System.Text.Json;

namespace QuoridorGUI
{
    public partial class MenuForm : Form
    {

        public static int port;
        public static int players { get; set; }
        public static bool started { get; set; }
        public MenuForm()
        {
            //WindowState = FormWindowState.Maximized;
            // Set the client size to match the working area of the screen
            //Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
           // ClientSize = new Size(workingArea.Width, workingArea.Height);
            started = false;
            InitializeComponent();
            SwitchPanel(MenuPanel);

        }

        private void StartButton_Click(object sender, EventArgs e)

        {
            SwitchPanel(startPanel);
            //started = true;
            //new GameForm().Show();

        }

        private void JoinButton_Click(object sender, EventArgs e)
        {
            SwitchPanel(join);

        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure to exit the game?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {

                Application.Exit();
            }
        }
        private void SwitchPanel(Panel panelToShow)
        {

            foreach (Control control in Controls)
            {
                if (control is Panel panel)
                    panel.Visible = false;
            }

            // Show the desired panel
            panelToShow.Visible = true;
        }

        private void startServer_Click(object sender, EventArgs e)
        {
            port = (int)numericUpDown1.Value;
            players = (int)numericUpDown2.Value;
            started = true;
            SwitchPanel(join);

        }


        private void UpdateTextBox(string text)
        {
            if (textBox1.InvokeRequired)
            {
                textBox1.Invoke(new Action<string>(UpdateTextBox), text);  // Replace textBox1 with the name of your TextBox control
            }
            else
            {
                textBox1.AppendText(text);  // Replace textBox1 with the name of your TextBox control
            }
        }

        private void changeColorButton_Click(object sender, EventArgs e)
        {
            var cd = new ColorDialog();
            cd.SolidColorOnly = true;
            cd.AllowFullOpen = true;
            cd.FullOpen = true;
            if (cd.ShowDialog() == DialogResult.OK)
            {
                colorPickPanel.BackColor = cd.Color;
            }
        }

        private void joinGame_Click(object sender, EventArgs e)
        {
            var client = new Client(nameText.Text, colorPickPanel.BackColor);
            client.Show();
            this.Hide();
        }
    }
}
