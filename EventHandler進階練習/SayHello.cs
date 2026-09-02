using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EventHandler進階練習
{
    internal class SayHello
    {
        public void SayHi(string name)
        {
            Console.WriteLine($"正在嘗試聯絡{name}...");
            Thread.Sleep(2000);


            Random random = new Random();
            int odds = random.Next(1, 11);
            if (odds < 3)
            {
                NotFoundHandler.SendMessage($"{name},聯絡不到...");
            }
            else if (odds > 2 && odds < 8)
            {
                ExpendSearch expendSearch = new ExpendSearch();
                expendSearch.Expend(name);
            }
            else if (odds > 7 && odds < 11)
            {
                ContactPerson contactPerson = new ContactPerson();
                contactPerson.Contact(name);

            }

        }


    }



    //8/20作業: 根據圖片的流程圖，做出其他路線出來。 其中SayHello 與 ExpendSearch 需要有機率，根據不同機率會呼叫不同條路線
    // 機率算法: random(1,11) 針對random的值 自行判斷該值落在哪一個區間
    // 例如: 1~2 連絡不到, 3~7擴大搜索 8~10 聯絡的到  假設random值為4 則代表落在擴大搜索區間，需要呼叫ExpendSearch類別 往下走路線

}
