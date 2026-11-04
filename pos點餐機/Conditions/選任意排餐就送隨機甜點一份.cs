using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機.Conditions
{
    internal class 選任意排餐就送隨機甜點一份 : DiscountCondition
    {
        public 選任意排餐就送隨機甜點一份(List<OrderItem> orderItems) : base(orderItems)
        {
        }

        public override void Discount()
        {
            string[] meats = new string[] { "牛排", "豬排", "雞排", "魷魚", "漢堡排", "雙拼排餐" };
            OrderItem checkMeats = orderItems.FirstOrDefault(x => meats.Contains(x.Name));
            string[] checkBoxes4 = new string[] { "布朗尼", "提拉米蘇", "伯爵巴斯克", "千層蛋糕" };
            Random random = new Random();
            int dessertNumber = random.Next(checkBoxes4.Length);
            if (checkMeats != null)
            {
                int qty = checkMeats.Quantity;
                orderItems.Add(new OrderItem($"(贈送)隨機甜點一份+{checkBoxes4[dessertNumber]}", 0, qty));
            }
        }
    }
}

