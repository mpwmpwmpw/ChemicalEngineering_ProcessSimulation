using System;

namespace DiagramDemoModel
{
    public class MaterialsPackage
    {
        //热力学物性包中包含物质的名称
        public string Name { set; get; }
        //包含物质的化学文摘号
        public string CAS { set; get; }
        //摩尔数 
        public double Mole { set; get; }
        //流速
        public double Rate { set; get; }
        //回收率
        public double Recover { set; get; }
        //在CoolProp物性库中的下标
        public int index { set; get; }

    }
}
