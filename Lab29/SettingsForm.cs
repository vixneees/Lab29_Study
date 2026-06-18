using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab29
{
    public partial class SettingsForm : Form
    {
        public ChatSettings Settings { get; private set; }

        public SettingsForm(ChatSettings settings)
        {
            InitializeComponent();

            Settings = settings;

            textBox1.Text = settings.Host;
            textBox2.Text = settings.Port.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                Settings.ChatFont = fontDialog1.Font;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Settings.Host = textBox1.Text;
            Settings.Port = int.Parse(textBox2.Text);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
