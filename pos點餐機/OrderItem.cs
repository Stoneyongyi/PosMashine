using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機
{
    public class OrderItem
    {
        public string Name;
        public int Price;
        public int Quantity;
        public OrderItem(string name, int price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        public OrderItem() { }

        public int Total => Price * Quantity;//唯獨




    }
}
