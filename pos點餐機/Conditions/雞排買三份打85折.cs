using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機.Conditions
{
    internal class 雞排買三份打85折 : DiscountCondition
    {
        public 雞排買三份打85折(List<OrderItem> orderItems) : base(orderItems)
        {
        }

        public override void Discount()
        {
            OrderItem checkPork = orderItems.FirstOrDefault(x => x.Name.Contains("雞排"));
            if (checkPork != null && checkPork.Quantity >= 3)
            {
                int qty = checkPork.Quantity / 3;
                orderItems.Add(new OrderItem("(折扣)雞排", -54, qty));

            }
        }
    }
}
