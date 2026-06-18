using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab29
{
    public class ChatSettings
    {
        public string Host { get; set; } = "235.5.5.1";
        public int Port { get; set; } = 8001;
        public Font ChatFont { get; set; } = new Font("Arial", 10);
    }
}
