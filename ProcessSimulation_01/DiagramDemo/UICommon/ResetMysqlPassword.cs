using DiagramDemo.BLL;
using System;
using System.Windows.Forms;

namespace ProgressControl.UI.UICommon
{
    public partial class ResetMysqlPassword : Form
    {
        public ResetMysqlPassword()
        {
            InitializeComponent();
        }

        private void button_confirm_Click(object sender, EventArgs e)
        {
            //判断旧密码是否正确，新密码不为空
            if (textBox_usedpassword.Text == MysqlManager.Instance.MysqlPassword && textBox_newpassword.Text != string.Empty)
            {
                MysqlManager.Instance.ResetPassword(textBox_newpassword.Text.ToString());
                DialogResult = DialogResult.OK;
                return;
            }
        }

        private void button_quit_Click(object sender, EventArgs e)
        {

        }
    }
}
