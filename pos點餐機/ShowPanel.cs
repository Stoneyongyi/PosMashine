using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機
{
    public class ShowPanel
    {
        public static FlowLayoutPanel CreatPanels(List<OrderItem> orderItems)
        {
            FlowLayoutPanel OrderPanelContainer = new FlowLayoutPanel();
            FlowLayoutPanel OrderPanel = new FlowLayoutPanel();



            for (int i = 0; i < orderItems.Count; i++)
            {
                OrderPanelContainer.Height = 50;

                Label labelName = new Label();
                Label labelPrice = new Label();
                Label labelQuantity = new Label();
                Label labelTotal = new Label();

                labelName.Height = 50;
                labelName.Width = 150;

                labelPrice.Height = 50;
                labelQuantity.Height = 50;

                labelTotal.Height = 50;
                OrderItem orderItem = orderItems[i];
                labelName.Text = orderItem.Name.Split('$')[0];
                labelPrice.Text = "$" + orderItem.Name.Split('$')[1];
                labelQuantity.Text = orderItem.Quantity.ToString();
                labelTotal.Text = orderItem.Total.ToString();

                OrderPanel.Controls.Add(labelName);
                OrderPanel.Controls.Add(labelPrice);
                OrderPanel.Controls.Add(labelQuantity);
                OrderPanel.Controls.Add(labelTotal);

                OrderPanelContainer.Controls.Add(OrderPanel);

            }
            return OrderPanelContainer;


        }
    }
}
