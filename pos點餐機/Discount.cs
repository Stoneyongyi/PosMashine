using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機
{
    internal class Discount
    {
        public static void DiscountOrder(string discountType, List<OrderItem> orderItems)
        {
            orderItems.RemoveAll(x => x.Name.Contains("折扣") || x.Name.Contains("贈送"));
            DiscountCondition discountCondtion=DiscountFactory.creatDiscount(discountType, orderItems);
            discountCondtion.Discount();
          

            ShowPanel.CreatPanels(orderItems);
        }
    }
}
