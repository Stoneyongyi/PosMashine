using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHandler進階練習
{
    internal class ContactPerson
    {
        public void Contact(string name)
        {
            Console.WriteLine($"成功接聽!");
            MessageHandler.SendMessage($"{name},你好嗎?");

        }
    }
}
