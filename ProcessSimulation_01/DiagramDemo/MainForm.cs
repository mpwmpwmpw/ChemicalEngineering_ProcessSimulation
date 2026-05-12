using System;
using System.Windows.Forms;
using System.IO;
using DiagramDemo.UICommon;
using DiagramDemo.BLL;

namespace DiagramDemo
{
    public partial class MainForm : Form
    {
        Manager manager;
        //显示是否录入成功
        static bool InsertStatue = true;
        private int count;
        public MainForm()
        {
            InitializeComponent();
            RefreshLogStatus();
            //定时执行
            Manager.timer_Tick();
        }
        //在页面打开时，需要读取数据库中的表是否存在，读取用户权限信息
        private void MainForm_Load(object sender, EventArgs e)
        {
        }
        private void 连接服务器ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MysqlManager.Instance.IsConnection && Manager.Instance.UserRight != string.Empty)
            {}
        }
        private void 流程模拟ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProcessSimulate homeForm = new ProcessSimulate();
            homeForm.ShowDialog();
        }
        private void 启动OPC连接ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OPCUI opcUI = new OPCUI();
            opcUI.Show();
        }     
        
        //用户权限管理界面
        private void 用户管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }
        //主界面，读取用户权限
        public void UserPremission()
        {
            for (int i = 0; i < Manager.Instance.UserList.Count; i++)
            {
                if (Manager.Instance.UserList[i].UserName == label_UserName.Text)
                {
                    Manager.Instance.UserRight = Manager.Instance.UserList[i].Right;
                }
            }
        }
        //用户点击登录
        private void label_User_Click(object sender, EventArgs e)
        {
            string Userlogin = String.Empty;
            DialogResult result = UserLogin.ShowUserLoginForm(out Userlogin);
            if (result == DialogResult.OK)
            {
                //点击确认，设置用户名
                label_UserName.Text = Userlogin;
                //设置当前用户权限
                UserPremission();
            }
            else
            {
                //如果当前用户权限为空，重置登录状态
                if (Manager.Instance.UserRight == String.Empty)
                {
                    label_UserName.Text = "登录";
                    return;
                }
                return;
            }
        }
        private void 连接数据库ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if (MysqlManager.Instance.SqlName == String.Empty)
            //    MessageBox.Show("请先新建或打开文件！");
            //else
            //{
                string Userlogin = String.Empty;
                DialogResult result = LoginMysqlHelper.LoginMysqlForm(out bool isconnect);
                if (result == DialogResult.OK)
                {
                }
                else
                {
                }
            //}
        }
        private void RefreshLogStatus()
        { }
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        { }
        private void timer1_Tick(object sender, EventArgs e)
        {
            //将当前时间更新在界面上
            label_DateTime.Text = DateTime.Now.ToString();
            //if (OPCManager.Instance.TryReLinkNum == 6)
            //{
            //    count++;
            //    if (count == 1)
            //    {
            //        MessageBox.Show("OPC通讯断开请尝试手动检测并重连！");
            //    }
            //}
        }
        private void 运行ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //如果流程数据合理，则打开数据运行窗口，否则关闭
            if(!ThermodynamicCalculateManager.Instance.FeasibilityAnalysis())
            {
                //进行数据合理性判断
                return;
            }
            foreach(string guid in ThermoPackageManager.Instance.FinalUnitsInfoDic.Keys)
            {
                //数据模块传输
                ThermodynamicCalculateManager.Instance.UnitMaterialTransfor(guid);
                //反应计算
                ThermodynamicCalculateManager.Instance.ReactionCalculate(guid);
                #region 判断设备模型种类并进行计算，需要统计流程图的逻辑循序，分步计算！（待优化）
                if (ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Shapename == "Rapezoid")
                {
                    //进行压缩机计算,将结果反馈到输出界面中
                    ThermodynamicCalculateManager.Instance.Compressor(guid);
                }
                if (ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Shapename == "OvalShape")
                {
                    //进行压缩机计算,将结果反馈到输出界面中
                    ThermodynamicCalculateManager.Instance.CSTR(guid);
                }
                if (ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Shapename == "Diamond")
                {
                    //进行压缩机计算,将结果反馈到输出界面中
                    MessageBox.Show(ThermodynamicCalculateManager.Instance.ExtendModule(guid, ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Extend.Date));
                }
                #endregion
            }
            //数据合理
            RunOutPut run = new RunOutPut();
            run.ShowDialog();
        }
        private void 连接ToolStripMenuItem_Click(object sender, EventArgs e)
        { }
        private void 用户管理ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (MysqlManager.Instance.IsConnection && Manager.Instance.UserRight == "adaminister")
            {
                UserPermission userPermission = new UserPermission();
                userPermission.Show();
            }
            else
            {
                MessageBox.Show("请登录并保持数据库连接！");
            }
        }
        private void 物性管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //PropsDataBase propsDataBase = new PropsDataBase();
            //propsDataBase.Show();
        }
        private void 模块数据设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
           ////流程模拟模块数据设置界面
           // SimulateAttribute simulateAttribute = new SimulateAttribute();
           // simulateAttribute.Show();
        }
        private void 清空数据ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //清空物料数据
            ThermoPackageManager.Instance.FinalUnitsInfoDic.Clear();
            //清空关联数据
            ThermoPackageManager.Instance.NameToGuid.Clear();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}

