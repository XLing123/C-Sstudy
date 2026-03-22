using System;

/// <summary>
/// QQ在线状态枚举，包含在线、离开、忙碌、隐身和离线五种状态
/// </summary>
enum E_QQtyepe
{
    Online ,
    Away ,
    Busy ,
    Invisible ,
    Offline,
}

enum E_CafeType
{
    M,
    L,
    E,
}

class Program
{
    static void Main()
    {
#region 练习题1
        //定义QQ在线状态枚举变量，并提示用户输入对应的数字来选择在线状态，然后将输入的数字转换为枚举类型并输出结果
        try
        {
           Console.WriteLine("请选择您的QQ在线状态:0-在线,1-离开,2-忙碌,3-隐身,4-离线");
           int type = int.Parse(Console.ReadLine());
           E_QQtyepe qQtyepe = (E_QQtyepe)type;
            Console.WriteLine($"您选择的QQ在线状态是: {qQtyepe}");
        }
        catch
        {
            Console.WriteLine("请输入有效的数字");
        }
        #endregion

#region 练习题2 

        /// <summary>
        /// 去星巴克买咖啡，分为中杯（35元），大杯（40元）和特大杯（43元），
        /// 请用户选择要购买的类型，用户选择后，打印：您购买了XX咖啡，价格是XX元
        /// </summary>

        try
        {
            Console.WriteLine("请选择您要购买的咖啡类型 (中杯0 - 大杯1 - 特大杯2)");
            int cafeType = int.Parse(Console.ReadLine());
            E_CafeType cType = (E_CafeType)cafeType;
            switch (cType)
            {
                case E_CafeType.M:
                    Console.WriteLine("您购买了Americano咖啡，价格是35元");
                    break;
                case E_CafeType.L:
                    Console.WriteLine("您购买了Latte咖啡，价格是40元");
                    break;   
                case E_CafeType.E:
                    Console.WriteLine("您购买了Espresso咖啡，价格是43元");
                    break;
                default:
                    Console.WriteLine("请选择有效的咖啡类型");
                    break;
            }

        }
        catch
        {
            Console.WriteLine("请输入有效的数字");
        }
#endregion
#region 练习题3
        /// 英雄练习题，最后打印英雄基本属性（攻击力，防御力，技能）
#endregion   
    }
       
}




