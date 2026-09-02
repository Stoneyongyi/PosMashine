using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHandler練習
{
    internal class MessageHandler
    {
        public static event EventHandler<StockInfo> OnReceivedStockMessage;

        public static void NotifyStockPrice(string stockId, int price)
        {
            OnReceivedStockMessage?.Invoke(null, new StockInfo(stockId, price));
        }
    }
}
