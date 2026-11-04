using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機.Conditions
{
    internal class 牛排搭配雞塊就送薯條一份與布朗尼一片 : DiscountCondition
    {
        public 牛排搭配雞塊就送薯條一份與布朗尼一片(List<OrderItem> orderItems) : base(orderItems)
        {
        }

        public override void Discount()
        {

            OrderItem checkBeef = orderItems.FirstOrDefault(x => x.Name.Contains("牛排"));
            OrderItem checkChickenNuggets = orderItems.FirstOrDefault(x => x.Name.Contains("雞塊"));
            if (checkBeef != null && checkChickenNuggets != null)
            {
                int qty = Math.Min(checkBeef.Quantity, checkChickenNuggets.Quantity);
                orderItems.Add(new OrderItem("(贈送)薯條", 0, qty));
                orderItems.Add(new OrderItem("(贈送)布朗尼", 0, qty));
            }
        }
    }
}
