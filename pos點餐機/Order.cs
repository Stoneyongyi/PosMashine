using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機
{
    internal class Order
    {
        public static List<OrderItem> Orders = new List<OrderItem>();


        public static FlowLayoutPanel AddOrder(OrderItem orderItem)
        {
            //7/8HW: 問G哥 LINQ的Any/Where/Frist/Last 這些是在幹嘛的 
            // 理解完之後就可以嘗試把這段程式碼改成LINQ的寫法
            OrderItem item = null;
            item = Orders.FirstOrDefault(x => x.Name == orderItem.Name);

            //for (int i = 0; i < Orders.Count; i++)
            //{

            //    if (Orders[i].Name == orderItem.Name)
            //    {

            //        item = Orders[i];
            //        break;

            //    }

            //}

            if (item == null)
            {
                Orders.Add(orderItem);

            }
            else
            {
                item.Quantity = orderItem.Quantity;

                if (item.Quantity == 0)
                {
                    Orders.Remove(item);
                }
            }

            return ShowPanel.CreatPanels(Orders);



        }




    }

}