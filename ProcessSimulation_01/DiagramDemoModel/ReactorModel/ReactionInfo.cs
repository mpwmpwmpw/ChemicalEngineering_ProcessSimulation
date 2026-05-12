using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramDemoModel
{
    public class ReactionInfo
    {
        public ReactionInfo(string reactionName)
        {
            if (reactionName == string.Empty)
            {
                return;
            }
            this.ReactionName = reactionName;
        }
        public ReactionInfo()
        {

        }
        //反应名称
        public string ReactionName { get; set; } = "";
        //反应物列表
        public List<ReactionPropInfo> ReactionPropslist { get; set; }
        //反应产物列表
        public List<ReactionProductPropInfo> ReactionProductPropslist { get; set; }
        //反应效率
        public Double ReactionRate { get; set; }
    }
}
