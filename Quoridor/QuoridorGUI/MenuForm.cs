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

        private TcpClient client;
        private NetworkStream stream;
        private string clientId;
        private Panel gamePanel;
        public static int port;
        public static int players { get; set; }
        public static bool started { get; set; }
        public MenuForm()
        {
            WindowState = FormWindowState.Maximized;

            // Set the client size to match the working area of the screen
            Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
            ClientSize = new Size(workingArea.Width, workingArea.Height);
            started = false;
            InitializeComponent();
            gamePanel = createPanel(600);
            createGameBoard(9, gamePanel);
            SwitchPanel(MenuPanel);
            clientId = Guid.NewGuid().ToString();


        }

        private void StartButton_Click(object sender, EventArgs e)

        {
            SwitchPanel(startPanel);
            //started = true;
            //new GameForm().Show();

        }

        private void JoinButton_Click(object sender, EventArgs e)
        {
            ConnectToServer();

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
            ConnectToServer();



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
        private void ConnectToServer()
        {
            try
            {
                client = new TcpClient("localhost", 1234);
                stream = client.GetStream();
                SendClientIdToServer();
                Console.WriteLine("Connected to server.");

                Thread serverListenThread = new Thread(new ThreadStart(ListenForServerUpdates));
                serverListenThread.Start();
            }
            catch (IOException e)
            {
                MessageBox.Show("Could not connect to server: " + e.Message);
            }
        }

        private void SendMoveToServer(string move)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(move);
            stream.Write(bytes, 0, bytes.Length);
            Console.WriteLine("Sent move to server: " + move);
        }
        private void SendMoveToServer(Move move)
        {
            if (client != null)
            {
                if (client.Connected)
                {
                    string jsonMove = JsonSerializer.Serialize(move);
                    byte[] buffer = Encoding.ASCII.GetBytes(jsonMove);
                    stream.Write(buffer, 0, buffer.Length);
                }
            }
        }

        private void sender_Click(object sender, EventArgs e)
        {
            SendMoveToServer(input.Text);
           // SwitchPanel(startPanel);
        }
        private void SendClientIdToServer()
        {
            byte[] bytes = Encoding.ASCII.GetBytes(clientId);
            stream.Write(bytes, 0, bytes.Length);
            Console.WriteLine("Sent client ID to server: " + clientId);
        }

        private void ListenForServerUpdates()
        {
            byte[] message = new byte[4096];
            int bytesRead;

            while (true)
            {
                bytesRead = stream.Read(message, 0, 4096);
                string serverMessage = Encoding.ASCII.GetString(message, 0, bytesRead);

                if (!string.IsNullOrEmpty(serverMessage))
                {
                    Console.WriteLine("Received update from server: " + serverMessage);
                    if (serverMessage == "start")
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            SwitchPanel(gamePanel);
                        });
                    }
                    else
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            Move move = JsonSerializer.Deserialize<Move>(serverMessage);
                            var btn =  borders[move.X, move.Y, move.horizontal?0:1];
                            btn.BackColor = Color.SaddleBrown;
                            var info = (ButtonInfo)btn.Tag;
                            info.used = true;
                            btn.Tag = info;
                            DisableUnavailabvleButtons(btn);
                            btn.BringToFront();
                            btn.Enabled = false;

                        });
                    }
                }


            }

        }


      
    }
}
