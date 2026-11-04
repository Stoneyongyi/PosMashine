using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機.Conditions
{
    internal class 牛排買二送一 : DiscountCondition
    {
        public 牛排買二送一(List<OrderItem> orderItems) : base(orderItems)
        {
        }

        public override void Discount()
        {
            OrderItem checkBeef = orderItems.FirstOrDefault(x => x.Name.Contains("牛排"));
            if (checkBeef != null && checkBeef.Quantity >= 2)
            {
                int qty = checkBeef.Quantity / 2;
                orderItems.Add(new OrderItem("(贈送)牛排", 0, qty));
            }
        }
    }
}
