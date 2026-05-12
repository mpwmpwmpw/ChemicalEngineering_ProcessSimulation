using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramDemoModel
{
    public class ReactionProductPropInfo
    {
        public ReactionProductPropInfo(string reactionproductpropName)
        {
            if (reactionproductpropName == string.Empty)
            {
                return;
            }
            this.ReactionProductPropName = reactionproductpropName;
        }

        //反应物质名称
        public string ReactionProductPropName { get; set; } = "";

        //反应常数
        public int ReactionProductPropNum { get; set; } = 1;
    }
}
