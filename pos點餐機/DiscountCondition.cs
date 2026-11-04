using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機
{
    internal abstract class DiscountCondition
    {
        public List<OrderItem> orderItems;

        public DiscountCondition(List<OrderItem> orderItems)
        {
            this.orderItems = orderItems;
        }

        public abstract void Discount();
    }
}
