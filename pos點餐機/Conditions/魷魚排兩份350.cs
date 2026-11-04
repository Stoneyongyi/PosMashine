using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機.Conditions
{
    internal class 魷魚排兩份350 : DiscountCondition
    {
        public 魷魚排兩份350(List<OrderItem> orderItems) : base(orderItems)
        {
        }

        public override void Discount()
        {
            OrderItem checkSquid = orderItems.FirstOrDefault(X => X.Name.Contains("魷魚"));
            if (checkSquid != null && checkSquid.Quantity >= 2)
            {
                int qty = checkSquid.Quantity / 2;
                orderItems.Add(new OrderItem("(折扣)魷魚", -10, qty));
            }
        }
    }
}
