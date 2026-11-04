using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機.Conditions
{
    internal class 全場消費一律85折 : DiscountCondition
    {
        public 全場消費一律85折(List<OrderItem> orderItems) : base(orderItems)
        {
        }

        public override void Discount()
        {
            int total = 0;
            foreach (OrderItem item in orderItems)
            {
                total += item.Total;
            }
            if (total > 0)
            {
                double discount = total * 0.15;
                orderItems.Add(new OrderItem("(折扣)打85折", -(int)discount, 1));
            }
        }
    }
}
