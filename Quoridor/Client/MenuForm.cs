using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using Common;
using System.Text.Json;

namespace QuoridorClient
{
    /// <summary>
    /// StartUp menu form
    /// </summary>
    public partial class MenuForm : Form
    {

        #region Fields
        /// <summary>
        /// Port of server
        /// </summary>
        public static int Port { get; private set; }

        /// <summary>
        /// Address of server
        /// </summary>
        public static string Address { get; private set; }

        /// <summary>
        /// Whether user wants to start server
        /// </summary>
        public static bool Started { get; set; }

        /// <summary>
        /// Whether the App shut be killed
        /// </summary>
        public static bool Shutdown { get; set; }
        #endregion

        #region Constructor
        public MenuForm()
        {
            InitializeComponent();
            SwitchPanel(MenuPanel);
        }
        #endregion

        #region Methods
        /// <summary>
        /// Switches to start Server panel when button is clicked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void StartButtonClick(object sender, EventArgs e)
        {
            SwitchPanel(startPanel);
        }

        /// <summary>
        /// Switches to join server Panel after the button ic clicked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void JoinButtonClick(object sender, EventArgs e)
        {
            SwitchPanel(join);
        }

        /// <summary>
        /// Exits the app
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ExitButtonClick(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure to exit the game?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Shutdown = true;
                Application.Exit();
            }
        }

        /// <summary>
        /// Switches to desired panel
        /// </summary>
        /// <param name="panelToShow">panel to dispaly to user</param>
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

        /// <summary>
        /// Starts the server
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void StartServerClick(object sender, EventArgs e)
        {
            Port = (int)serverPortNumeric.Value;

            Address = serverAddressTextBox.Text;
            if (!IPAddress.TryParse(Address, out _))
            {
                MessageBox.Show("Address must be a valid IP Address");
                return;
            }

            var name = adminName.Text;
            if (Port < 1024 || Port > 65535)
            {
                MessageBox.Show("Port must be between 1024 and 65535");
                return;
            }
            if (name.Length == 0)
            {
                MessageBox.Show("Name must have at least 1 character");
                return;
            }
            Started = true;
            InitializeGameClient(name, Address, Port, true);

        }

        /// <summary>
        /// Joins the server
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void JoinServerClick(object sender, EventArgs e)
        {
            Port = (int)clientPortNumeric.Value;
            Address = addressTextBox.Text;
            if (!IPAddress.TryParse(Address, out _))
            {
                MessageBox.Show("Address must be a valid IP Address");
                return;
            }
            if (Port < 1024 || Port > 65535)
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
            InitializeGameClient(name, Address, Port);
        }

        /// <summary>
        /// Attempts to client to a server on Address and Port with the name provided
        /// </summary>
        /// <param name="name">Name of the client</param>
        /// <param name="port">server Port</param>
        /// <param name="admin">server Address</param>
        private void InitializeGameClient(string name, string address, int port, bool admin = false)
        {
            Client client = new Client(name, this, admin);
            try
            {
                client.ConnectToServer(address,port);
                client.Show();
                this.Hide();
            }
            catch (ClientConnectionException ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
           
        }

        /// <summary>
        /// Switches back to menu panel
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BackButtonClick(object sender, EventArgs e)
        {
            SwitchPanel(MenuPanel);
        }

        /// <summary>
        /// Handles form closing
        /// </summary>
        /// <param name="e"></param>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Environment.Exit(0);
            base.OnFormClosing(e);
        }
        #endregion
    }
}
