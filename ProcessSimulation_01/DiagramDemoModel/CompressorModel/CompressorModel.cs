using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramDemoModel
{
    public class CompressorModel
    {
        #region 用户输入
        //出口压力
        public double stages { get; set; } = double.NaN;
        //绝热系数
        public double refluxratio { get; set; } = double.NaN;
        //等熵效率
        public double condenserpressure { get; set; } = double.NaN;
        #endregion

        #region 输出结果
        //出口温度
        public Double Rmin { get; set; } = Double.NaN;
        //压缩机功耗
        public Double Nmin { get; set; } = Double.NaN;
        #endregion
    }
}
