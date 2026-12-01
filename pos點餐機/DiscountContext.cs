using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機
{
    internal class DiscountContext
    {
        private DiscountCondition discountCondition;

        public void choiceDiscount(DiscountCondition discount)
        {
            this.discountCondition = discount;
        }
        public void ExecuteDiscount()
        {
            if (discountCondition != null)
            {
                discountCondition.Discount();
            }
        }
    }
}
