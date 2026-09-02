using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EventHandler進階練習
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Program =>  SayHello => ExpendSearch => ContactPerson
            //Program <= ContactPerson
            MessageHandler.OnReceivedMessage += MessageHandler_OnReceivedMessage;
            NotFoundHandler.NotFoundMessage += NotFoundHandler_NotFound;
            ExpendHandler.OnExpendMessage += ExpendHandler_OnExpendMessage;

            Console.WriteLine("請輸入姓名:");
            string name = Console.ReadLine();
            SayHello sayHello = new SayHello();
            sayHello.SayHi(name);


            Console.ReadKey();
        }

        private static void ExpendHandler_OnExpendMessage(object sender, string e)
        {
            Console.WriteLine(e);
        }

        private static void NotFoundHandler_NotFound(object sender, string e)
        {
            Console.WriteLine(e);
        }

        private static void MessageHandler_OnReceivedMessage(object sender, string e)
        {
            Console.WriteLine(e);
        }
    }
}

//8/20作業: 根據圖片的流程圖，做出其他路線出來。 其中SayHello 與 ExpendSearch 需要有機率，根據不同機率會呼叫不同條路線
// 機率算法: random(1,11) 針對random的值 自行判斷該值落在哪一個區間
// 例如: 1~2 連絡不到, 3~7擴大搜索 8~10 聯絡的到  假設random值為4 則代表落在擴大搜索區間，需要呼叫ExpendSearch類別 往下走路線
