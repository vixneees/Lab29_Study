using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Lab29
{
    public partial class Form1 : Form
    {
        bool alive = false;
        UdpClient client;

        IPAddress groupAddress;

        string userName;

        ChatSettings settings = new ChatSettings();

        string logFile = "chat_log.txt";

        int LOCALPORT => settings.Port;
        int REMOTEPORT => settings.Port;
        string HOST => settings.Host;

        public Form1()
        {
            InitializeComponent();

            button1.Enabled = true;
            button2.Enabled = false;
            button4.Enabled = false;

            chatTextBox.ReadOnly = true;

            groupAddress = IPAddress.Parse(settings.Host);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            userName = textBox1.Text;
            textBox1.ReadOnly = true;

            try
            {
                client = new UdpClient(LOCALPORT);
                client.JoinMulticastGroup(groupAddress);
                alive = true;

                Task receiveTask = new Task(ReceiveMessages);
                receiveTask.Start();

                string message = userName + " зайшов у чат";
                SendInternal(message);

                button1.Enabled = false;
                button2.Enabled = true;
                button4.Enabled = true;

                WriteLog(message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ReceiveMessages()
        {
            try
            {
                while (alive)
                {
                    IPEndPoint remoteIp = null;
                    byte[] data = client.Receive(ref remoteIp);

                    string message = Encoding.Unicode.GetString(data);

                    this.Invoke(new MethodInvoker(() =>
                    {
                        string time = DateTime.Now.ToShortTimeString();
                        chatTextBox.Text = time + " " + message + "\r\n" + chatTextBox.Text;
                    }));

                    WriteLog(message);
                }
            }
            catch (ObjectDisposedException)
            {
                if (!alive)
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                string message = $"{userName}: {textBox2.Text}";

                SendInternal(message);
                WriteLog("Ви: " + message);

                textBox2.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ExitChat();
        }

        private void ExitChat()
        {
            string message = userName + " вийшов з чату";

            SendInternal(message);
            WriteLog(message);

            alive = false;

            client.DropMulticastGroup(groupAddress);
            client.Close();

            button1.Enabled = true;
            button2.Enabled = false;
            button4.Enabled = false;
            textBox1.ReadOnly = false;
        }

        private void SendInternal(string message)
        {
            byte[] data = Encoding.Unicode.GetBytes(message);
            client.Send(data, data.Length, HOST, REMOTEPORT);
        }

        private void WriteLog(string message)
        {
            File.AppendAllText(logFile, $"{DateTime.Now}: {message}{Environment.NewLine}");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SettingsForm form = new SettingsForm(settings);

            if (form.ShowDialog() == DialogResult.OK)
            {
                chatTextBox.Font = settings.ChatFont;
                groupAddress = IPAddress.Parse(settings.Host);
                MessageBox.Show("Налаштування оновлено!");
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (alive)
            {
                ExitChat();
            }
        }
    }
}
