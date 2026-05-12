using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramDemoModel
{
    public  class CalculateInfo
    {
        //模块初始化
        public CalculateInfo(string guid)
        {
            this.Guid = guid;
            this.Pressure = string.Empty;
            this.Temperature = string.Empty;    
            this.Phase = string.Empty;
            this.MaterialsAtribute = new List<MaterialsOutAttribute>();
        }
        //模块的唯一标识符
        private string Guid { get; set; }
        //模块的相位
        private string Phase { get; set; }
        //模块中的温度
        private string Temperature { get; set; }
        //模块中的压力
        private string Pressure { get; set; }
        //模块中的不同物质的物质属性集成数组
        private List<MaterialsOutAttribute> MaterialsAtribute { get; set; }
    }
}
