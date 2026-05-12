using DiagramDemo.BLL;
using System;
using System.Windows.Forms;

namespace DiagramDemo.UICommon
{
    public partial class UserLoginWindow : Form
    {
        //存储用户的登录名
        public string username ;
        MysqlManager mysqlManager;
        public UserLoginWindow()
        {
            InitializeComponent();
        }

        private void button_OK_Click(object sender, EventArgs e)
        {
            //判断用户名和账号密码非空之后，查找数据库，是否存在用户信息
            if (textBox_UserName.Text != string.Empty && textBox_UserPassword.Text != string.Empty)
            {
                // 优先判断内存中的默认超级管理员身份，如果存在则优先匹配
                if ((textBox_UserName.Text == Manager.Instance.AdminUserName) && (textBox_UserPassword.Text == Manager.Instance.AdminUserPassword))
                {
                    username = textBox_UserName.Text;
                    Manager.Instance.UserRight = "adaminister";
                    Manager.Instance.UserName = textBox_UserName.Text;
                    Manager.Instance.Password = textBox_UserPassword.Text;
                    DialogResult = DialogResult.OK;
                    return;
                }
                //验证不是超级管理员之后，对数据库中的user权限表的数据进行匹配
                for (int i = 0; i < Manager.Instance.UserList.Count; i++)
                {
                    if ((Manager.Instance.UserList[i].UserName == textBox_UserName.Text) && (Manager.Instance.UserList[i].Password == textBox_UserPassword.Text))
                    {
                        username = textBox_UserName.Text;
                        Manager.Instance.UserName = textBox_UserName.Text;
                        Manager.Instance.Password = textBox_UserPassword.Text;
                        DialogResult = DialogResult.OK;
                    }
                }
            }          
        }

        private void button_Quit_Click(object sender, EventArgs e)
        {
            if (Manager.Instance.UserRight!= String.Empty)
            {
                DialogResult result =
                MessageBox.Show("确定要退出当前账号吗？", "确认退出", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    //将当前用户权限置空
                    Manager.Instance.UserRight = String.Empty;
                }
                DialogResult = DialogResult.Cancel;
            }
            DialogResult = DialogResult.Cancel;
        }

        private void UserLoginWindow_Load(object sender, EventArgs e)
        {
            textBox_UserName.Text = Manager.Instance.UserName;
            textBox_UserPassword.Text = Manager.Instance.Password;
        }
    }
}
