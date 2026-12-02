using pos點餐機.Conditions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機
{
    internal class Discount


    {
        public static void DiscountOrder(string discountType, List<OrderItem> orderItems)
        {
            orderItems.RemoveAll(x => x.Name.Contains("折扣") || x.Name.Contains("贈送"));
            //DiscountCondition discountCondtion = DiscountFactory.creatDiscount(discountType, orderItems);
            //discountCondtion.Discount();
            DiscountContext context = new DiscountContext();

            Type type = Type.GetType($"pos點餐機.Conditions.{discountType}");
            DiscountCondition discountCondition = (DiscountCondition)CreateObject(type, orderItems);
            context.choiceDiscount(discountCondition);


            //if (discountType == "牛排買二送一")
            //{
            //    context.choiceDiscount(new 牛排買二送一(orderItems));
            //}
            //else if (discountType == "魷魚排兩份350")
            //{
            //    context.choiceDiscount(new 魷魚排兩份350(orderItems));
            //}
            //else if (discountType == "豬排買三份300元")
            //{
            //    context.choiceDiscount(new 豬排買三份300元(orderItems));
            //}
            //else if (discountType == "雞排買三份打85折")
            //{
            //    context.choiceDiscount(new 雞排買三份打85折(orderItems));
            //}
            //else if (discountType == "豬排搭洋蔥圈就送紅茶一杯")
            //{
            //    context.choiceDiscount(new 豬排搭洋蔥圈就送紅茶一杯(orderItems));
            //}
            //else if (discountType == "牛排搭配雞塊就送薯條一份與布朗尼一片")
            //{
            //    context.choiceDiscount(new 牛排搭配雞塊就送薯條一份與布朗尼一片(orderItems));
            //}
            //else if (discountType == "漢堡排搭薯條150")
            //{
            //    context.choiceDiscount(new 漢堡排搭薯條150(orderItems));
            //}
            //else if (discountType == "選任意排餐就送隨機甜點一份")
            //{
            //    context.choiceDiscount(new 選任意排餐就送隨機甜點一份(orderItems));
            //}
            //else if (discountType == "雙拼排餐搭雞米花搭珍珠奶茶打7折")
            //{
            //    context.choiceDiscount(new 雙拼排餐搭雞米花搭珍珠奶茶打7折(orderItems));
            //}
            //else if (discountType == "任選三杯飲料送一杯(最便宜品項)")
            //{
            //    context.choiceDiscount(new 任選三杯飲料送一杯_最便宜品項_(orderItems));
            //}
            //else if (discountType == "所有甜點消費滿350打8折")
            //{
            //    context.choiceDiscount(new 所有甜點消費滿350打8折(orderItems));
            //}
            //else if (discountType == "全場消費滿300折50")
            //{
            //    context.choiceDiscount(new 全場消費滿300折50(orderItems));
            //}
            //else if (discountType == "全場消費一律85折")
            //{
            //    context.choiceDiscount(new 全場消費一律85折(orderItems));
            //}


            context.ExecuteDiscount();


            ShowPanel.CreatPanels(orderItems);
        }

        static object CreateObject(Type type, List<OrderItem> orderItems)
        {
            object obj = Activator.CreateInstance(type, new object[] { (orderItems) });
            return obj;
        }




    }
}
