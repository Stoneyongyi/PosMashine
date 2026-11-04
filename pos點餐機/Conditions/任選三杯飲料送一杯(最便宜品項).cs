using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機.Conditions
{
    internal class 任選三杯飲料送一杯_最便宜品項_ : DiscountCondition
    {
        public 任選三杯飲料送一杯_最便宜品項_(List<OrderItem> orderItems) : base(orderItems)
        {
        }

        public override void Discount()
        {
            string[] drinks = new string[] { "紅茶", "綠茶", "奶茶", "芒果冰沙", "珍珠奶茶" };
            List<OrderItem> checkDrinks = orderItems.Where(x => drinks.Contains(x.Name)).ToList();/*.OrderBy(x=>x.Price).FirstOrDefault();*/
            int count = 0;
            for (int i = 0; i < checkDrinks.Count; i++)
            {
                int qty = checkDrinks[i].Quantity;
                count += qty;

            }
            if (count >= 3)
            {
                OrderItem orderItem = checkDrinks.OrderBy(x => x.Price).FirstOrDefault();

                orderItems.Add(new OrderItem("(贈送)" + orderItem.Name, 0, count / 3));

            }
        }
    }
}
