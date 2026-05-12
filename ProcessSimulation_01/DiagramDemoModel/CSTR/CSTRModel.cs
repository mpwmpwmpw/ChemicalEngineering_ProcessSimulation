using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramDemoModel
{
    public class CSTRModel
    {
        #region 用户输入
        //反应热
        public double fanyingre { get; set; } = double.NaN;
        //冷却剂温度
        public double lenqueji { get; set; } = double.NaN;
        //比热容
        public double birerong { get; set; } = double.NaN;
        //密度
        public double midu { get; set; } = double.NaN;
        //指数因子
        public double zhishuyinzi { get; set; } = double.NaN;
        //速率常数
        public double sulvchangshu { get; set; } = double.NaN;
        //热传递项
        public double rechuandixiang { get; set; } = double.NaN;
        //反应器容积
        public double fanyingqirongji { get; set; } = double.NaN;

        //是否为OPC通信
        public bool OPC = false;
        //间隔时间
        public double time { get; set; }
        //位号
        public int index = 0;
        #endregion

        #region 输出结果
        //物料浓度
        public Double[] Rmin = new double[61];
        //反应器温度
        public Double[] Nmin = new double[61];
        //反应器温度(控制)
        public Double[] Xmin = new double[61];
        //反应器温度
        #endregion
    }
}
