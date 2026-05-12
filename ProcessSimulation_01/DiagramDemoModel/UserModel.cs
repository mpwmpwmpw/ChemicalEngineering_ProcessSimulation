using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramDemoModel
{
    public class UserModel
    {
        //数据框中的数据读取信息
        //用户名
        public string UserName { set; get; }
        //用户账号
        public string Password { set; get; }
        //用户权限
        public string Right { set; get; }
    }
}
