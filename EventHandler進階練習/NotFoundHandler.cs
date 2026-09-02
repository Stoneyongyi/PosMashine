using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHandler進階練習
{
    internal class NotFoundHandler
    {
        public static event EventHandler<string> NotFoundMessage;

        public static void SendMessage(string message)
        {
            NotFoundMessage?.Invoke(null, message);
        }
    }
}
