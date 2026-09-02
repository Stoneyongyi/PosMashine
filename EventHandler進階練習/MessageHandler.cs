using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHandler進階練習
{
    internal class MessageHandler
    {
        public static event EventHandler<string> OnReceivedMessage;

        public static void SendMessage(string message)
        {
            OnReceivedMessage?.Invoke(null, message);
        }
    }
}
