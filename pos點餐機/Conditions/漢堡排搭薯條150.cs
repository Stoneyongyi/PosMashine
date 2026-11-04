using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機.Conditions
{
    internal class 漢堡排搭薯條150 : DiscountCondition
    {
        public 漢堡排搭薯條150(List<OrderItem> orderItems) : base(orderItems)
        {
        }

        public override void Discount()
        {
            OrderItem checkPatty = orderItems.FirstOrDefault(x => x.Name == "漢堡排");
            OrderItem chechFries = orderItems.FirstOrDefault(x => x.Name.Contains("薯條"));
            if (checkPatty != null && chechFries != null)
            {
                int qty = Math.Min(checkPatty.Quantity, chechFries.Quantity);
                orderItems.Add(new OrderItem("(折扣)套餐組合", -30, qty));
            }
        }
    }
}
