namespace pos點餐機
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            label1 = new Label();
            totalBox = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            flowLayoutPanel3 = new FlowLayoutPanel();
            flowLayoutPanel4 = new FlowLayoutPanel();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            orderPanel = new FlowLayoutPanel();
            comboBox1 = new ComboBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(1225, 728);
            button1.Name = "button1";
            button1.Size = new Size(128, 60);
            button1.TabIndex = 1;
            button1.Text = "計算";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1383, 743);
            label1.Name = "label1";
            label1.Size = new Size(91, 30);
            label1.TabIndex = 2;
            label1.Text = "總金額:";
            // 
            // totalBox
            // 
            totalBox.AutoSize = true;
            totalBox.Location = new Point(1500, 743);
            totalBox.Name = "totalBox";
            totalBox.Size = new Size(27, 30);
            totalBox.TabIndex = 2;
            totalBox.Text = "0";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(58, 50);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(397, 330);
            flowLayoutPanel1.TabIndex = 4;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Location = new Point(517, 51);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(402, 330);
            flowLayoutPanel2.TabIndex = 4;
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.Location = new Point(58, 443);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            flowLayoutPanel3.Size = new Size(397, 330);
            flowLayoutPanel3.TabIndex = 4;
            // 
            // flowLayoutPanel4
            // 
            flowLayoutPanel4.Location = new Point(517, 444);
            flowLayoutPanel4.Name = "flowLayoutPanel4";
            flowLayoutPanel4.Size = new Size(402, 330);
            flowLayoutPanel4.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 9);
            label2.Name = "label2";
            label2.Size = new Size(61, 30);
            label2.TabIndex = 2;
            label2.Text = "主餐";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(517, 10);
            label3.Name = "label3";
            label3.Size = new Size(61, 30);
            label3.TabIndex = 2;
            label3.Text = "副餐";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(58, 410);
            label4.Name = "label4";
            label4.Size = new Size(61, 30);
            label4.TabIndex = 5;
            label4.Text = "飲料";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(517, 410);
            label5.Name = "label5";
            label5.Size = new Size(61, 30);
            label5.TabIndex = 6;
            label5.Text = "甜點";
            // 
            // orderPanel
            // 
            orderPanel.Location = new Point(970, 12);
            orderPanel.Name = "orderPanel";
            orderPanel.Size = new Size(592, 705);
            orderPanel.TabIndex = 7;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "牛排買二送一", "豬排搭洋蔥圈就送紅茶一杯", "雞排買三份打85折", "魷魚排兩份350", "漢堡排搭薯條150", "雙拼排餐搭雞米花搭珍珠奶茶打7折", "任選三杯飲料送一杯(最便宜品項)", "選任意排餐就送隨機甜點一份", "牛排搭配雞塊就送薯條一份與布朗尼一片", "豬排買三份300元", "所有甜點消費滿350打8折", "全場消費滿300折50", "全場消費一律85折" });
            comboBox1.Location = new Point(970, 740);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(242, 38);
            comboBox1.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(14F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1580, 807);
            Controls.Add(comboBox1);
            Controls.Add(orderPanel);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(flowLayoutPanel4);
            Controls.Add(flowLayoutPanel3);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(totalBox);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button1;
        private Label label1;
        private Label totalBox;
        private FlowLayoutPanel flowLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel2;
        private FlowLayoutPanel flowLayoutPanel3;
        private FlowLayoutPanel flowLayoutPanel4;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private FlowLayoutPanel orderPanel;
        private ComboBox comboBox1;
    }
}