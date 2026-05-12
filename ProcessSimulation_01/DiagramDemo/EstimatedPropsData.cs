using DiagramDemo.BLL;
using System;
using System.Windows.Forms;

namespace DiagramDemo
{
    public partial class EstimatedPropsData : Form
    {
        public EstimatedPropsData()
        {
            InitializeComponent();
        }
        //页面启动是触发的事件
        private void PropsDataBase_Load(object sender, EventArgs e)
        {
            //数据初始化
            GetDataBaseInfo();
        }
        //插入数据操作
        private void button_Add_Click(object sender, EventArgs e)
        {
            {
                if (textBox_name.Text == "" )
                {
                    MessageBox.Show("请输入完整的物质信息！");
                }
                else
                {
                    string s;
                    for (int row = dataGridView_propsinform.Rows.Count - 2; row >= 0; row--)
                    {
                        s = dataGridView_propsinform.Rows[row].Cells[0].Value.ToString();
                        if (s.Equals(textBox_name.Text))
                        {
                            MessageBox.Show("该账号已存在！");
                            return;
                        }
                    }
                    string[] list = { textBox_name.Text};
                    MysqlManager.Instance.AddRowData(MysqlStoreEnum.StoreEnum.propattribute, "user", list);
                    GetDataBaseInfo();
                }
            }
        }
        //删除数据操作
        private void button_Delete_Click(object sender, EventArgs e)
        {
            //添加确认框
            DialogResult dr = MessageBox.Show("确定删除当前数据段？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (dr == DialogResult.OK)
            {
                MysqlManager.Instance.DeleteRowData(MysqlStoreEnum.StoreEnum.user, "user", textBox_name.Text.ToString());
            }
            GetDataBaseInfo();
        }
        //读取用户信息操作
        private void GetDataBaseInfo()
        {
            dataGridView_propsinform.DataSource = MysqlManager.Instance.GetData(MysqlStoreEnum.StoreEnum.propattribute, "user");
            //BindingSource bd = new BindingSource();//法二显示在dataGridView1
            //bd.DataSource = sdr;
            //dataGridView1.DataSource = bd;
            dataGridView_propsinform.Columns[0].HeaderText = "温度";
            dataGridView_propsinform.Columns[1].HeaderText = "压力";
            dataGridView_propsinform.Columns[2].HeaderText = "摩尔密度";
            dataGridView_propsinform.Columns[2].HeaderText = "质量密度";
            dataGridView_propsinform.Columns[2].HeaderText = "摩尔比焓";
            dataGridView_propsinform.Columns[2].HeaderText = "质量比焓";
            dataGridView_propsinform.Columns[2].HeaderText = "还原温度";
            dataGridView_propsinform.Columns[2].HeaderText = "最高温度";
            dataGridView_propsinform.Columns[2].HeaderText = "最低温度";
            dataGridView_propsinform.Columns[2].HeaderText = "三相温度";
            dataGridView_propsinform.Columns[2].HeaderText = "导热系数";
            dataGridView_propsinform.Columns[2].HeaderText = "临界质量密度";
            dataGridView_propsinform.Columns[2].HeaderText = "还原质量密度";
            dataGridView_propsinform.Columns[2].HeaderText = "临界摩尔密度";
            dataGridView_propsinform.Columns[2].HeaderText = "还原摩尔密度";
            dataGridView_propsinform.Columns[2].HeaderText = "最大压力极限";
            dataGridView_propsinform.Columns[2].HeaderText = "最小压力极限";
            dataGridView_propsinform.Columns[2].HeaderText = "临界温度";
            dataGridView_propsinform.Columns[2].HeaderText = "临界压力";
            dataGridView_propsinform.Columns[2].HeaderText = "比热容";
            dataGridView_propsinform.Columns[2].HeaderText = "黏度";
            dataGridView_propsinform.Columns[2].HeaderText = "熵";
            dataGridView_propsinform.Columns[2].HeaderText = "焓";
            //ColumnHeadersDefaultCellstyle可以将列标题设置为居中
        }
        public enum IdentityEnum
        {
            
        }
        //单击单元任意部分触发事件
        private void dataGridView_userinform_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ////将当前选择的行数据中的用户姓名填入文本框中、、
            //textBox_name.Text = dataGridView_propsinform.Rows[dataGridView_propsinform.CurrentCell.RowIndex].Cells[0].Value.ToString();
            ////将当前选择的行数据中的用户密码填入文本框中
            //textBox_password.Text = dataGridView_propsinform.Rows[dataGridView_propsinform.CurrentCell.RowIndex].Cells[1].Value.ToString();
            ////将当前选择的行数据中的用户权限填入文本框中
            //comboBox_identity.Text = dataGridView_propsinform.Rows[dataGridView_propsinform.CurrentCell.RowIndex].Cells[2].Value.ToString();
        }

        private void button_Alter_Click(object sender, EventArgs e)
        {
            //添加确认框
            DialogResult dr = MessageBox.Show("确认修改当前文件？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (dr == DialogResult.OK)
            {
                //string[] list = { textBox_name.Text, textBox_password.Text, comboBox_identity.Text };
                //MysqlManager.Instance.UpdateUserRowDate(MysqlStoreEnum.StoreEnum.user, "user", list, textBox_name.Text.ToString());
            }
            GetDataBaseInfo();
        }

        private void textBoxvaporpressure_MouseDown(object sender, MouseEventArgs e)
        {
            label_Unit.Text = "kPa/℃";
        }

        private void labelsaturationvaporpressure_MouseDown(object sender, MouseEventArgs e)
        {
            label_Unit.Text = "kPa/℃";
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
