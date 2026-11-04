using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機.Conditions
{
    internal class 雙拼排餐搭雞米花搭珍珠奶茶打7折 : DiscountCondition
    {
        public 雙拼排餐搭雞米花搭珍珠奶茶打7折(List<OrderItem> orderItems) : base(orderItems)
        {
        }

        public override void Discount()
        {
            OrderItem checkMeats = orderItems.FirstOrDefault(x => x.Name.Contains("雙拼排餐"));
            OrderItem checkChickenPop = orderItems.FirstOrDefault(x => x.Name.Contains("雞米花"));
            OrderItem checkDrink = orderItems.FirstOrDefault(x => x.Name.Contains("珍珠奶茶"));
            if (checkMeats != null && checkChickenPop != null && checkDrink != null)
            {
                int[] qtys = new int[] { checkMeats.Quantity, checkChickenPop.Quantity, checkDrink.Quantity };
                int number = 0;
                for (int i = 0; i < qtys.Length; i++)
                {

                    if (qtys[i] > number)
                    {
                        number = qtys[i];
                    }


                }
                orderItems.Add(new OrderItem("(折扣)打7折", -114, number));
            }
        }
    }
}
