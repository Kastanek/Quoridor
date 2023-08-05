using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using Quoridor;
using System.Text.Json;

namespace QuoridorClient
{
    public partial class MenuForm : Form
    {

        public static int port { get; private set; }
        public static string address { get; private set; }
        public static bool started { get; set; }
        public static bool Shutdown { get; set; }
        public MenuForm()
        {
            //WindowState = FormWindowState.Maximized;
            // Set the client size to match the working area of the screen
            //Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
            // ClientSize = new Size(workingArea.Width, workingArea.Height);
          
           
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
                Shutdown = true;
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
            port = (int)serverPortNumeric.Value;

            var name = adminName.Text;
            if (port < 1024 || port > 65535)
            {
                MessageBox.Show("Port must be between 1024 and 65535");
                return;
            }
            if (name.Length == 0)
            {
                MessageBox.Show("Name must have at least 1 character");
                return;
            }
            started = true;
            InitializeGameClient(name, port, true);

        }


        private void joinGame_Click(object sender, EventArgs e)
        {
            port = (int)clientPortNumeric.Value;
            if (port < 1024 || port > 65535)
            {
                MessageBox.Show("Port must be between 1024 and 65535");
                return;
            }
            var name = nameText.Text;
            if (name.Length == 0)
            {
                MessageBox.Show("Name must have at least 1 character");
                return;
            }
            InitializeGameClient(name, port);
        }

        private void InitializeGameClient(string name, int port, bool admin = false)
        {
            Client client;
            try
            {
                client = new Client(name, port, admin);
            }
            catch (ClientConnectionException ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            client.Show();
            this.Hide();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            SwitchPanel(MenuPanel);
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Shutdown = true;
            base.OnFormClosing(e);
        }

    }
}
