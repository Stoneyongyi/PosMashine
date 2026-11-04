using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機.Conditions
{
    internal class 所有甜點消費滿350打8折 : DiscountCondition
    {
        public 所有甜點消費滿350打8折(List<OrderItem> orderItems) : base(orderItems)
        {
        }

        public override void Discount()
        {
            string[] desserts = new string[] { "布朗尼", "提拉米蘇", "伯爵巴斯克", "千層蛋糕" };
            List<OrderItem> checkDesserts = orderItems.Where(x => desserts.Contains(x.Name)).ToList();
            int total = 0;
            for (int i = 0; i < checkDesserts.Count; i++)
            {
                int qty = checkDesserts[i].Total;
                total += qty;
            }
            if (total >= 350)
            {

                double discount = total * 0.2;
                orderItems.Add(new OrderItem("(折扣)打8折", -(int)discount, 1));

            }
        }
    }
}
