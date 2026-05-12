using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramDemoModel
{
    public class DSTWUModel
    {
        #region 用户输入
        //塔板数
        public int stages{ get; set; } = 0;
        //回流比
        public double refluxratio { get; set; } =   double.NaN;
        //冷凝器压力
        public double condenserpressure { get; set; } = double.NaN;
        //再沸器压力
        public double reboilerpressure { get; set; } = double.NaN;
        //轻组分名称
        public string Lname { get; set; } = string.Empty;
        //轻组分回收率
        public double Lrecover { get; set; } = Double.NaN;
        //重组分名称
        public string Hname { get; set; } = string.Empty;
        //重组分回收率
        public double Hrecover { get; set; } = Double.NaN;
        #endregion

        #region 输出结果
        //最小回流比
        public Double Rmin { get; set; } = Double.NaN;
        //最小理论板数
        public Double Nmin { get; set; } = Double.NaN;
        //理论塔板数
        public Double N { get; set; } = Double.NaN;
        //进料板数
        public Double Nin { get; set; } = Double.NaN;
        #endregion
    }
}
