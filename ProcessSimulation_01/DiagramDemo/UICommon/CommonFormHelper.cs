using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiagramDemo.UICommon
{
    public static class CommonFormHelper
    {
        /// <summary>
        /// 通用输入框
        /// </summary>
        /// <param name="inputHelperStr">输入框顶部提示字符串</param>
        /// <param name="strText">输入返回的字符串</param>
        /// <returns></returns>
        public static DialogResult ShowStringInputCommonForm(string inputHelperStr ,out string strText)
        {
            string strTemp = String.Empty;
            StringInputCommonForm dlg = new StringInputCommonForm(inputHelperStr);
            dlg.TextHandler = (str) => { strTemp = str; };
            DialogResult result = dlg.ShowDialog();
            strText = strTemp;

            return result;
        }
    }
}
