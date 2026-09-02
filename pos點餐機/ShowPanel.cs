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
            FlowLayoutPanel orderPanelContainer = new FlowLayoutPanel();
            orderPanelContainer.Width = 500;
            orderPanelContainer.Height = 700;
            orderPanelContainer.BorderStyle = BorderStyle.FixedSingle;

            FlowLayoutPanel flowLayoutPanels = new FlowLayoutPanel();
            flowLayoutPanels.FlowDirection = FlowDirection.LeftToRight;
            //flowLayoutPanels.WrapContents = false;
            flowLayoutPanels.Width = 500;
            flowLayoutPanels.Height = 50;
            Label titleName = new Label();
            Label titlePrice = new Label();
            Label titleQuantity = new Label();
            Label titleTotal = new Label();
            titleName.Width = 110;
            titlePrice.Width = 110;
            titleQuantity.Width = 110;
            titleTotal.Width = 110;

            titleName.Height = 50;
            titlePrice.Height = 50;
            titleQuantity.Height = 50;
            titleTotal.Height = 50;



            titleName.Text = "品名";
            titlePrice.Text = "單價";
            titleQuantity.Text = "數量";
            titleTotal.Text = "合計";
            flowLayoutPanels.Controls.Add(titleName);
            flowLayoutPanels.Controls.Add(titlePrice);
            flowLayoutPanels.Controls.Add(titleQuantity);
            flowLayoutPanels.Controls.Add(titleTotal);
            orderPanelContainer.Controls.Add(flowLayoutPanels);


            for (int i = 0; i < orderItems.Count; i++)
            {
                FlowLayoutPanel orderPanel = new FlowLayoutPanel();
                orderPanel.FlowDirection = FlowDirection.LeftToRight;
                flowLayoutPanels.Width = 500;
                orderPanel.Width = 500;
                orderPanel.Height = 50;

                Label labelName = new Label();
                Label labelPrice = new Label();
                Label labelQuantity = new Label();
                Label labelTotal = new Label();


                labelName.Height = 50;
                labelPrice.Height = 50;
                labelQuantity.Height = 50;
                labelTotal.Height = 50;

                labelName.Width = 110;
                labelPrice.Width = 110;
                labelQuantity.Width = 110;
                labelTotal.Width = 110;


                OrderItem orderItem = orderItems[i];
                labelName.Text = orderItem.Name;
                labelPrice.Text = orderItem.Price.ToString();
                labelQuantity.Text = orderItem.Quantity.ToString();
                labelTotal.Text = orderItem.Total.ToString();

                orderPanel.Controls.Add(labelName);
                orderPanel.Controls.Add(labelPrice);
                orderPanel.Controls.Add(labelQuantity);
                orderPanel.Controls.Add(labelTotal);

                orderPanelContainer.Controls.Add(orderPanel);

            }

            MessageHandler.NotifyDetailPanel(orderPanelContainer);
            return orderPanelContainer;


        }
    }
}
