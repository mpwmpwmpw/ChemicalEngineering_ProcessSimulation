using System;
using System.Windows.Forms;

namespace DiagramDemo.UICommon
{
    public class UserLogin
    {
        /// <summary>
        /// 用户登录框
        /// </summary>
        /// <param name="inputHelperStr">输入框顶部提示字符串</param>
        /// <param name="strText">输入返回的用户名</param>
        /// <returns></returns>
        public static DialogResult ShowUserLoginForm(out string strText)
        {
            string strTemp = String.Empty;
            UserLoginWindow dlg = new UserLoginWindow();
            DialogResult result = dlg.ShowDialog();
            strTemp = dlg.username;
            strText = strTemp;
            return result;
        }
    }
}
