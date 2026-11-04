using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機.Conditions
{
    internal class 豬排買三份300元 : DiscountCondition
    {
        public 豬排買三份300元(List<OrderItem> orderItems) : base(orderItems)
        {
        }

        public override void Discount()
        {
            OrderItem checkPork = orderItems.FirstOrDefault(x => x.Name.Contains("豬排"));
            if (checkPork != null && checkPork.Quantity >= 3)
            {
                int qty = checkPork.Quantity / 3;
                orderItems.Add(new OrderItem("(折扣)豬排", -30, qty));

            }
        }
    }
}
