using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機.Conditions
{
    internal class 豬排搭洋蔥圈就送紅茶一杯 : DiscountCondition
    {
        public 豬排搭洋蔥圈就送紅茶一杯(List<OrderItem> orderItems) : base(orderItems)
        {
        }

        public override void Discount()
        {
            OrderItem checkPork = orderItems.FirstOrDefault(x => x.Name.Contains("豬排"));
            OrderItem checkOnin = orderItems.FirstOrDefault(x => x.Name.Contains("洋蔥圈"));
            if (checkPork != null && checkOnin != null)
            {
                int qty = Math.Min(checkPork.Quantity, checkOnin.Quantity);
                orderItems.Add(new OrderItem("(贈送)紅茶", 0, qty));

            }
        }
    }
}
