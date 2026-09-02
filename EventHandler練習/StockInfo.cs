using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHandler練習
{
    internal class StockInfo
    {
        public string StockID { get; set; }
        public int Price { get; set; }

        public StockInfo(string StockID, int Price)
        {
            this.StockID = StockID;
            this.Price = Price;
        }
    }
}
