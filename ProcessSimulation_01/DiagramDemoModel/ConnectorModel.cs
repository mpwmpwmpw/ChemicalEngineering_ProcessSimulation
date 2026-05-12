using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramDemoModel
{
    public class ConnectorModel
    {
        public ConnectorModel(int direction,string guid)
        {
            this.guid = guid;
            this.connectordirection = direction;
        }
        //连接方向
        public int connectordirection { get; set; } = 0;
        //连接模块的guid数值
        public string guid { get; set; } = string.Empty;
    }
}
