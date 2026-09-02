using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EventHandler進階練習
{
    internal class ExpendSearch
    {
        public void Expend(string name)
        {
            Console.WriteLine($"正在進行擴大搜索中...嘗試擴大搜尋{name}");
            Thread.Sleep(2000);
            Console.WriteLine($"成功搜尋到{name} 正在撥打電話中");



            Random random = new Random();
            int odds = random.Next(1, 11);

            if (odds < 6)
            {
                NotFoundHandler.SendMessage($"{name},連絡不到...");
            }
            else if (odds > 5 && odds < 11)
            {
                ContactPerson contactPerson = new ContactPerson();
                contactPerson.Contact(name);
            }

        }
    }
}
