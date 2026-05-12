using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramDemoModel
{
    public class ReactionPropInfo
    {
        public ReactionPropInfo(string reactionpropName)
        {
            if (reactionpropName == string.Empty)
            {
                return;
            }
            this.ReactionPropName = reactionpropName;
        }

        //反应物质名称
        public string ReactionPropName { get; set; } = "";
        //反应常数
        public int ReactionPropNum { get; set; } = 1;
        //反应比率
        public double ReactionPropRate { get; set; } = 1.0;
    }
}
