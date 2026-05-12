using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramDemoModel
{
    public class OPCModel
    {
        //listView1数据框中的数据读取属性
        //订阅内容
        public string Name { set; get; }
        //通讯质量
        public string Quality { set; get; }
        //数据数值
        public string Value { set; get; }
        //通讯时间
        public string Time { set; get; }
        //设置位号
        public int Position { set; get; }
        //数据类型
        public string Type { set; get; }
    }
}

