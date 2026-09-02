using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHandler進階練習
{
    internal class ExpendHandler
    {
        public static event EventHandler<string> OnExpendMessage;

        public static void SendMessagr(string message)
        {
            OnExpendMessage?.Invoke(null, message);
        }
    }
}
