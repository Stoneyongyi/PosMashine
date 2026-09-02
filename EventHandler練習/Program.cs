using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EventHandler練習
{
    internal class Program
    {
        // 委派 分為四種: Action Func EventHander delegate

        static void Main(string[] args)
        {
            // 打招呼 => 聯絡對方
            // 打招呼 => 擴大搜索 => 聯絡對方
            // 打招呼 => 找不到人
            // 打招呼 => 擴大搜索 => 找不到人




            // A => B => C => D
            // A <= B <= C <= D

            // A => B => C 
            // A <= B <= C 

            // A  => C 
            // A  <= C 

            // A  => C => D
            // A  <= C <= D





            // 事件接收者(訂閱/註冊者) subscribe

            MessageHandler.OnReceivedStockMessage += Program_stockHandler;


            // 觀察/推送者 publish
            MessageHandler.NotifyStockPrice("2330", 2330);
            MessageHandler.NotifyStockPrice("2330", 2335);
            MessageHandler.NotifyStockPrice("2330", 2345);
            MessageHandler.NotifyStockPrice("2330", 2355);

            Console.ReadKey();
        }

        private static void Program_stockHandler(object sender, StockInfo e)
        {
            Console.WriteLine($"股價通知: {e.StockID} 目前現架:{e.Price}");
        }
    }
}
