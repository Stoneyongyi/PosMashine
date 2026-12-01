using pos點餐機.Conditions;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機
{
    internal class DiscountFactory
    {

        public static DiscountCondition creatDiscount(string discountType, List<OrderItem> orderItems)
        {

            DiscountCondition condition = null;
            if (discountType == "牛排買二送一")
            {
                condition = new 牛排買二送一(orderItems);
            }
            else if (discountType == "魷魚排兩份350")
            {
                condition = new 魷魚排兩份350(orderItems);
            }
            else if (discountType == "豬排買三份300元")
            {
                condition = new 豬排買三份300元(orderItems);
            }
            else if (discountType == "雞排買三份打85折")
            {
                condition = new 雞排買三份打85折(orderItems);
            }
            else if (discountType == "豬排搭洋蔥圈就送紅茶一杯")
            {
                condition = new 豬排搭洋蔥圈就送紅茶一杯(orderItems);
            }
            else if (discountType == "牛排搭配雞塊就送薯條一份與布朗尼一片")
            {
                condition = new 牛排搭配雞塊就送薯條一份與布朗尼一片(orderItems);
            }
            else if (discountType == "漢堡排搭薯條150")
            {
                condition = new 漢堡排搭薯條150(orderItems);
            }
            else if (discountType == "選任意排餐就送隨機甜點一份")
            {
                condition = new 選任意排餐就送隨機甜點一份(orderItems);
            }
            else if (discountType == "雙拼排餐搭雞米花搭珍珠奶茶打7折")
            {
                condition = new 雙拼排餐搭雞米花搭珍珠奶茶打7折(orderItems);
            }
            else if (discountType == "任選三杯飲料送一杯(最便宜品項)")
            {
                condition = new 任選三杯飲料送一杯_最便宜品項_(orderItems);
            }
            else if (discountType == "所有甜點消費滿350打8折")
            {
                condition = new 所有甜點消費滿350打8折(orderItems);
            }
            else if (discountType == "全場消費滿300折50")
            {
                condition = new 全場消費滿300折50(orderItems);
            }
            else if (discountType == "全場消費一律85折")
            {
                condition = new 全場消費一律85折(orderItems);
            }



            return condition;
        }
    }
}
