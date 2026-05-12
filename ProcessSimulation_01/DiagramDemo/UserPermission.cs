using DiagramDemo.BLL;
using System;
using System.Windows.Forms;

namespace DiagramDemo
{
    public partial class UserPermission : Form
    {
        public UserPermission()
        {
            InitializeComponent();
        }
        //页面启动是触发的事件
        private void UserPermission_Load(object sender, EventArgs e)
        {
            //数据初始化
            GetUserInfo();
            //是否初始化
            UIHelper.EnumConvertHelper.BindToEnumNameWithTranslate(comboBox_identity, typeof(IdentityEnum));
        }
        //插入数据操作
        private void button_Add_Click(object sender, EventArgs e)
        {
            {
                if (textBox_name.Text == "" || textBox_password.Text == "")
                {
                    MessageBox.Show("请输入完整的用户信息！");
                }
                else
                {
                    string s;
                    for (int row = dataGridView_userinform.Rows.Count - 2; row >= 0; row--)
                    {
                        s = dataGridView_userinform.Rows[row].Cells[0].Value.ToString();
                        if (s.Equals(textBox_name.Text))
                        {
                            MessageBox.Show("该账号已存在！");
                            return;
                        }
                    }
                    string[] list = { textBox_name.Text, textBox_password.Text, comboBox_identity.Text };
                    MysqlManager.Instance.AddRowData(MysqlStoreEnum.StoreEnum.user, "user", list);
                    GetUserInfo();
                }
            }
        }
        //删除数据操作
        private void button_Delete_Click(object sender, EventArgs e)
        {
            //添加确认框
            DialogResult dr = MessageBox.Show("确定删除当前文件？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (dr == DialogResult.OK)
            {
                MysqlManager.Instance.DeleteRowData(MysqlStoreEnum.StoreEnum.user, "user", textBox_name.Text.ToString());
            }
            GetUserInfo();
        }
        //读取用户信息操作
        private void GetUserInfo()
        {
            dataGridView_userinform.DataSource = MysqlManager.Instance.GetData(MysqlStoreEnum.StoreEnum.user, "user");
            //BindingSource bd = new BindingSource();//法二显示在dataGridView1
            //bd.DataSource = sdr;
            //dataGridView1.DataSource = bd;
            dataGridView_userinform.Columns[0].HeaderText = "用户姓名";
            dataGridView_userinform.Columns[1].HeaderText = "密码";
            dataGridView_userinform.Columns[2].HeaderText = "身份";
            //ColumnHeadersDefaultCellstyle可以将列标题设置为居中
        }
        public enum IdentityEnum
        {
            /// <summary>
            /// 超级管理员
            /// </summary>
            adaminister = 0,
            /// <summary>
            /// 工程师
            /// </summary>
            engineer = 1,
            /// <summary>
            /// 操作员
            /// </summary>
            operater = 2,
        }
        //单击单元任意部分触发事件
        private void dataGridView_userinform_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //将当前选择的行数据中的用户姓名填入文本框中
            textBox_name.Text = dataGridView_userinform.Rows[dataGridView_userinform.CurrentCell.RowIndex].Cells[0].Value.ToString();
            //将当前选择的行数据中的用户密码填入文本框中
            textBox_password.Text = dataGridView_userinform.Rows[dataGridView_userinform.CurrentCell.RowIndex].Cells[1].Value.ToString();
            //将当前选择的行数据中的用户权限填入文本框中
            comboBox_identity.Text = dataGridView_userinform.Rows[dataGridView_userinform.CurrentCell.RowIndex].Cells[2].Value.ToString();
        }

        private void button_Alter_Click(object sender, EventArgs e)
        {
            //添加确认框
            DialogResult dr = MessageBox.Show("确认修改当前文件？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (dr == DialogResult.OK)
            {
                string[] list = { textBox_name.Text, textBox_password.Text, comboBox_identity.Text };
                MysqlManager.Instance.UpdateUserRowDate(MysqlStoreEnum.StoreEnum.user, "user", list, textBox_name.Text.ToString());
            }
            GetUserInfo();
        }
    }
}
