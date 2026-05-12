using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiagramDemo.UICommon
{
    public class LoginMysqlHelper
    {
        public static DialogResult LoginMysqlForm(out bool isconnect)
        {
            bool strTemp = false;
            LoginMysql dlg = new LoginMysql();
            DialogResult result = dlg.ShowDialog();
            strTemp = dlg.isconnect;
            isconnect = strTemp;
            return result;
        }
    }
}