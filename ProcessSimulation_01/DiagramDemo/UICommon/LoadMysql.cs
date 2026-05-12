using DiagramDemo.BLL;
using ProgressControl.UI.UICommon;
using System;
using System.Windows.Forms;

namespace DiagramDemo.UICommon
{
    public partial class LoginMysql : Form
    {
        //用来判断当前数据库是否连接
        public bool isconnect;
        public LoginMysql()
        {
            InitializeComponent();
            //if (MysqlManager.Instance.IsConnection = true)
            //{
            //    this.button_confirm.Visible = false;
            //}
        }
        private void button_confirm_Click(object sender, EventArgs e)
        {
            //判断服务器，端口号，用户名非空之后(密码可能为空)，连接数据库，是否能连接上
            if (textBox_server.Text != string.Empty && textBox_port.Text != string.Empty && textBox_username.Text != string.Empty)
            {
                if (MysqlManager.Instance.IsConnect(textBox_server.Text, textBox_port.Text, textBox_username.Text, textBox_password.Text))
                {
                    MysqlManager.Instance.IsConnection = true;
                    //连接成功，将数据存入MysqlManager中
                    MysqlManager.Instance.MysqlServer = textBox_server.Text.ToString();
                    MysqlManager.Instance.MysqlPort   = textBox_port.Text.ToString();
                    MysqlManager.Instance.MysqlUserName = textBox_username.Text.ToString();
                    MysqlManager.Instance.MysqlPassword = textBox_password.Text.ToString();
                    //连接成功，初始化数据库数据。
                    MysqlManager.Instance.CreateStore(MysqlStoreEnum.StoreEnum.propattribute);
                    MysqlManager.Instance.CreateStore(MysqlStoreEnum.StoreEnum.user);
                    //MysqlManager.Instance.CreateStore(MysqlStoreEnum.StoreEnum.SignalRTLibrary);
                    //MysqlManager.Instance.CreateStore(MysqlStoreEnum.StoreEnum.SignalHLibrary);
                    MysqlManager.Instance.CreateTable(MysqlStoreEnum.StoreEnum.user, "user");
                    MysqlManager.Instance.GetData(MysqlStoreEnum.StoreEnum.user, "user");
                    DialogResult = DialogResult.OK;
                    return;
                }
                else
                {
                    MessageBox.Show("数据库连接失败，请检查设置是否正确。");
                }
                return;
            }
        }

        private void button_cancel_Click(object sender, EventArgs e)
        {
            if (MysqlManager.Instance.IsConnection = true)
            {
                DialogResult result =
                MessageBox.Show("确定要修改数据库密码吗？", "确认更改", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    //调用数据库密码修改窗口,重置密码
                    ResetMysqlPassword dlg = new ResetMysqlPassword();
                    dlg.ShowDialog();
                }
                DialogResult = DialogResult.Cancel;
            }
            DialogResult = DialogResult.Cancel;
        }

        private void LoginMysql_Load(object sender, EventArgs e)
        {
            //若之前已经成功登录，将数据库连接数据显示出来
            textBox_server.Text = MysqlManager.Instance.MysqlServer;
            textBox_port.Text = MysqlManager.Instance.MysqlPort;
            textBox_username.Text = MysqlManager.Instance.MysqlUserName;
        }

    }
}
