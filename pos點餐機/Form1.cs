using System.Diagnostics;
using System.Drawing.Text;
using System.Windows.Forms;

namespace pos點餐機
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            #region
            //版本1
            //if (checkBox1.Checked == false)
            //{
            //    checkBox1.Checked = true;
            //}
            //else
            //{
            //    checkBox1.Checked = false;
            //}


            //版本2 三元運算
            //checkBox1.Checked = checkBox1.Checked == false ? true : false;


            //版本3 反向邏輯
            //checkBox1.Checked = !checkBox1.Checked;


            //int total = 0;

            //if (checkBox1.Checked == true)
            //{
            //    string[] datas = checkBox1.Text.Split('$');
            //    total += int.Parse(datas[1]);
            //    totalBox.Text = total.ToString();
            //}
            //else
            //{
            //    total += 0;
            //    totalBox.Text = total.ToString();
            //}

            //if (checkBox2.Checked == true)
            //{
            //    string[] datas = checkBox2.Text.Split('$');
            //    total += int.Parse(datas[1]);
            //    totalBox.Text = total.ToString();
            //}
            //else
            //{
            //    total += 0;
            //    totalBox.Text = total.ToString();
            //}

            //if (checkBox3.Checked == true)
            //{
            //    string[] datas = checkBox3.Text.Split('$');
            //    total += int.Parse(datas[1]);
            //    totalBox.Text = total.ToString();
            //}
            //else
            //{
            //    total += 0;
            //    totalBox.Text = total.ToString();
            //}


            //基本款
            //int total = 0;

            //if (checkBox1.Checked == true)
            //{
            //    string[] datas = checkBox1.Text.Split('$');
            //    total += int.Parse(datas[1]);
            //}

            //if (checkBox2.Checked == true)
            //{
            //    string[] datas = checkBox2.Text.Split('$');
            //    total += int.Parse(datas[1]);
            //}
            //if (checkBox3.Checked == true)
            //{
            //    string[] datas = checkBox3.Text.Split('$');
            //    total += int.Parse(datas[1]);
            //}

            //totalBox.Text = total.ToString();
            #endregion

            orderPanel.Controls.Clear();

            #region 版本2
            FlowLayoutPanel flowLayoutPanels = new FlowLayoutPanel();
            flowLayoutPanels.Width = orderPanel.Width;
            flowLayoutPanels.Height = 50;
            flowLayoutPanels.BorderStyle = BorderStyle.FixedSingle;

            Label labelName = new Label();
            Label labelPrice = new Label();
            Label labelQuantity = new Label();
            Label labelTotal = new Label();
            labelName.Height = 50;
            labelName.Width = 150;
            labelPrice.Height = 50;
            labelQuantity.Height = 50;
            labelTotal.Height = 50;
            labelName.Text = "品名";
            labelPrice.Text = "單價";
            labelQuantity.Text = "數量";
            labelTotal.Text = "合計";
            flowLayoutPanels.Controls.Add(labelName);
            flowLayoutPanels.Controls.Add(labelPrice);
            flowLayoutPanels.Controls.Add(labelQuantity);
            flowLayoutPanels.Controls.Add(labelTotal);
            orderPanel.Controls.Add(flowLayoutPanels);


            int total1 = Total(flowLayoutPanel1);
            int total2 = Total(flowLayoutPanel2);
            int total3 = Total(flowLayoutPanel3);
            int total4 = Total(flowLayoutPanel4);

            int total = total1 + total2 + total3 + total4;
            totalBox.Text = total.ToString();

            #endregion




        }

        private int Total(FlowLayoutPanel flowLayoutPanel)
        {
            int total = 0;

            List<FlowLayoutPanel> panels = flowLayoutPanel.Controls.OfType<FlowLayoutPanel>().ToList();


            for (int i = 0; i < panels.Count; i++)
            {
                CheckBox checkBox = (CheckBox)panels[i].Controls[0];
                int price = int.Parse(checkBox.Text.Split('$')[1]);

                NumericUpDown numericUpDown = (NumericUpDown)panels[i].Controls[1];
                int quantity = (int)numericUpDown.Value;

                if (checkBox.Checked == true && quantity > 0)
                {

                    int subtotal = price * quantity;

                    total += subtotal;

                    FlowLayoutPanel flowLayoutPanels = new FlowLayoutPanel();
                    flowLayoutPanels.Width = orderPanel.Width;
                    flowLayoutPanels.Height = 50;
                    //flowLayoutPanels.BorderStyle = BorderStyle.FixedSingle;
                    Label labelName = new Label();
                    Label labelPrice = new Label();
                    Label labelQuantity = new Label();
                    Label labelTotal = new Label();

                    labelName.Height = 50;
                    labelName.Width = 150;

                    labelPrice.Height = 50;

                    labelQuantity.Height = 50;

                    labelTotal.Height = 50;
                    labelName.Text = checkBox.Text.Split('$')[0];
                    labelPrice.Text = "$" + checkBox.Text.Split('$')[1];
                    labelQuantity.Text = quantity.ToString();
                    labelTotal.Text = subtotal.ToString();
                    flowLayoutPanels.Controls.Add(labelName);
                    flowLayoutPanels.Controls.Add(labelPrice);
                    flowLayoutPanels.Controls.Add(labelQuantity);
                    flowLayoutPanels.Controls.Add(labelTotal);
                    orderPanel.Controls.Add(flowLayoutPanels);







                }


            }
            return total;

        }

        private void CheckBox_CheckedChanged(object? sender, EventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            //checkBox.Parent.Controls[1];從當下父容器往下找[checkbox]
            Debug.WriteLine(checkBox.Tag);
            NumericUpDown numericUpDown = (NumericUpDown)checkBox.Tag;
            int price = int.Parse(checkBox.Text.Split('$')[1]);

            //orderPanel.Controls.Clear();//已被下面MessageHandler取代

            if (checkBox.Checked == true)
            {
                numericUpDown.Value = 1;
                totalBox.Text = (int.Parse(totalBox.Text) + numericUpDown.Value * price).ToString();

            }
            else
            {
                numericUpDown.Value = 0;

                totalBox.Text = (int.Parse(totalBox.Text) + numericUpDown.Value * price).ToString();

            }
            OrderItem orderItem = new OrderItem();
            orderItem.Name = checkBox.Text.Split('$')[0];
            orderItem.Price = int.Parse(checkBox.Text.Split('$')[1]);
            orderItem.Quantity = (int)numericUpDown.Value;
            //orderItem.Total = int.Parse(totalBox.Text) + (int)numericUpDown.Value * price;
            string discountType = comboBox1.Text;
            Order.AddOrder(orderItem, discountType);
            //orderPanel.Controls.Add(orderDetail);//已被下面MessageHandler取代



            //7/14 HW: 現在我已經可以透過 Order.AddOrder(orderItem); 拿到資料流中
            //完整明細的FlowlayoutPanel 。所以作業需要將整份panel 直接清空畫面後放上去
            //並且拿掉 CreateOrderDetai
            ///以上完成211~224可以刪減的程度

        }



        private void CreateMenus(string[] checkBoxes, FlowLayoutPanel flowLayoutPanel)
        {

            for (int i = 0; i < checkBoxes.Length; i++)
            {
                FlowLayoutPanel Panel = new FlowLayoutPanel();
                Panel.Width = flowLayoutPanel.Width;
                //Panel.BorderStyle = BorderStyle.FixedSingle;
                Panel.Height = 50;
                CheckBox checkBox = new CheckBox();
                checkBox.Text = checkBoxes[i];
                checkBox.Width = Panel.Width / 2;
                checkBox.Height = 50;


                checkBox.CheckedChanged += CheckBox_CheckedChanged;//
                NumericUpDown numericUpDown = new NumericUpDown();
                numericUpDown.Width = 80;

                numericUpDown.ValueChanged += NumericUpDown_ValueChanged;
                numericUpDown.Tag = checkBox;//不懂問G大哥
                checkBox.Tag = numericUpDown;




                Panel.Controls.Add(checkBox);
                Panel.Controls.Add(numericUpDown);
                flowLayoutPanel.Controls.Add(Panel);


            }
        }

        private void NumericUpDown_ValueChanged(object? sender, EventArgs e)
        {

            NumericUpDown numericUpDown = (NumericUpDown)sender;//跟as是一樣的，sender as NumericUpDown
            CheckBox checkBox = (CheckBox)numericUpDown.Tag;

            //orderPanel.Controls.Clear();//已被下面MessageHandler取代

            if (numericUpDown.Value > 0)
            {
                checkBox.Checked = true;


            }
            else
            {
                checkBox.Checked = false;

            }
            OrderItem orderItem = new OrderItem();
            orderItem.Name = checkBox.Text.Split('$')[0];
            orderItem.Price = int.Parse(checkBox.Text.Split('$')[1]);
            orderItem.Quantity = (int)numericUpDown.Value;
            string discountType = comboBox1.Text;
            Order.AddOrder(orderItem, discountType);
            //orderPanel.Controls.Add(orderDetail);//已被下面MessageHandler取代
        }
        #region 曾經的CreatOrderDetail
        //private void CreatOrderDetail()//已被FlowLayoutPanel orderDetail=Order.AddOrder(orderItem);取代
        //{

        //    orderPanel.Controls.Clear();

        //    FlowLayoutPanel flowLayoutPanels = new FlowLayoutPanel();
        //    flowLayoutPanels.Width = orderPanel.Width;
        //    flowLayoutPanels.Height = 50;
        //    flowLayoutPanels.BorderStyle = BorderStyle.FixedSingle;

        //    Label labelName = new Label();
        //    Label labelPrice = new Label();
        //    Label labelQuantity = new Label();
        //    Label labelTotal = new Label();
        //    labelName.Height = 50;
        //    labelName.Width = 150;
        //    labelPrice.Height = 50;
        //    labelQuantity.Height = 50;
        //    labelTotal.Height = 50;
        //    labelName.Text = "品名";
        //    labelPrice.Text = "單價";
        //    labelQuantity.Text = "數量";
        //    labelTotal.Text = "合計";
        //    flowLayoutPanels.Controls.Add(labelName);
        //    flowLayoutPanels.Controls.Add(labelPrice);
        //    flowLayoutPanels.Controls.Add(labelQuantity);
        //    flowLayoutPanels.Controls.Add(labelTotal);
        //    orderPanel.Controls.Add(flowLayoutPanels);

        //    int total1 = Total(flowLayoutPanel1);
        //    int total2 = Total(flowLayoutPanel2);
        //    int total3 = Total(flowLayoutPanel3);
        //    int total4 = Total(flowLayoutPanel4);

        //    int total = total1 + total2 + total3 + total4;
        //    totalBox.Text = total.ToString();
        //}
        #endregion 

        private void Form1_Load(object sender, EventArgs e)
        {

            string[] checkBoxes1 = new string[] { "牛排$140", "豬排$110", "雞排$120", "魷魚$180", "漢堡排$120", "雙拼排餐$280" };
            string[] checkBoxes2 = new string[] { "雞塊$65", "薯條$60", "洋蔥圈$45", "雞米花$55", "蘋果派$45", "炸雞腿$60" };
            string[] checkBoxes3 = new string[] { "紅茶$25", "綠茶$25", "奶茶$25", "芒果冰沙$90", "珍珠奶茶$45" };
            string[] checkBoxes4 = new string[] { "布朗尼$120", "提拉米蘇$160", "伯爵巴斯克$200", "千層蛋糕$180" };

            CreateMenus(checkBoxes1, flowLayoutPanel1);
            CreateMenus(checkBoxes2, flowLayoutPanel2);
            CreateMenus(checkBoxes3, flowLayoutPanel3);
            CreateMenus(checkBoxes4, flowLayoutPanel4);


            //MessageHandler.NotifyStockPrice(FlowLayoutPanel )

            MessageHandler.OnReceivedDetailPanel += MessageHandler_OnReceivedDetailPanel;



        }

        private void MessageHandler_OnReceivedDetailPanel(object? sender, FlowLayoutPanel e)
        {
            orderPanel.Controls.Clear();
            orderPanel.Controls.Add(e);
        }


    }
}