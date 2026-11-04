using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機.Conditions
{
    internal class 全場消費滿300折50 : DiscountCondition
    {
        public 全場消費滿300折50(List<OrderItem> orderItems) : base(orderItems)
        {
        }

        public override void Discount()
        {
            int total = 0;
            foreach (OrderItem item in orderItems)
            {
                total += item.Total;
            }
            if (total >= 300)
            {
                int qty = total / 300;
                orderItems.Add(new OrderItem("(折扣)折50", -50, qty));
            }
        }
    }
}
