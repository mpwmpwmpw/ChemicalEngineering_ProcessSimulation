using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Threading;
using DiagramDemo.BLL;
using OPCAutomation;

namespace DiagramDemo
{
    public partial class OPCUI : BaseForm
    {
        //获取OPC连接的单例类
        OPCManager OPCManager;
        MysqlManager mysqlManager;
        #region 控件大小随窗体大小等比例缩放
        //定义当前窗体的宽度
        private float x;
        //定义当前窗体的高度
        private float y;
        private void OPCUI_Resize(object sender, EventArgs e)
        {
            float newx = (this.Width) / x;
            float newy = (this.Height) / y;
            setControls(newx, newy, this, this.comboBox_FontSize.SelectedItem.ToString());
        }
        #endregion
        public OPCUI()
        {
            OPCManager = OPCManager.Instance;
            InitializeComponent();
            //设置自适应
            x = this.Width;
            y = this.Height;
            setTag(this);
            TextBox_IPAddress.Text = "127.0.0.1";
            this.comboBox_ProcessingMode.SelectedIndex = 0;
            this.comboBox_FontSize.SelectedIndex = 0;
            //定时执行
            DispatcherTimer timer = new DispatcherTimer();
            timer.Tick += new EventHandler(timer_Tick);
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Start();
            //定时执行
            OPCManager.timer_Tick();
        }
        /// <summary>
        /// 定时获取OPC数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer_Tick(object sender, EventArgs e)
        {
            if (listView_DataDisplay.Items.Count > 0 & comboBox_ProcessingMode.SelectedIndex == 2)
            {
                for (int i = 0; i < listView_DataDisplay.Items.Count; i++)
                {
                    listView_DataDisplay.Items[i].SubItems[1].Text = OPCManager.OPCList[i].Value;
                    if (OPCManager.OPCList[i].Quality == "4")
                    {
                        listView_DataDisplay.Items[i].SubItems[2].Text = "Bad";
                    }
                    else
                    {
                        listView_DataDisplay.Items[i].SubItems[2].Text = "Good";
                    }
                    // listView_DataDisplay.Items[i].SubItems[2].Text = OPCManager.OPCList[i].Quality;
                    listView_DataDisplay.Items[i].SubItems[3].Text = OPCManager.OPCList[i].Position.ToString();
                }
            }
        }
        /// <summary>
        /// 当前选择的信号
        /// </summary>
        public string CurrentSelectOPC
        {
            //根据listbox_IP中选择的项
            get
            {
                if (this.listBox_IP.SelectedItem == null)
                {
                    return null;
                }
                return this.listBox_IP.SelectedItem.ToString();
            }
        }
        /// <summary>
        /// 字体改变
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void comboBox_FontSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            float newx = (this.Width) / x;
            float newy = (this.Height) / y;
            setControls(newx, newy, this, this.comboBox_FontSize.SelectedItem.ToString());
        }
        /// <summary>
        /// 用户点击连接，获取IP地址下的服务器列表
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_Connent_Click(object sender, EventArgs e)
        {
            try
            {
                //清空combobox1 控件
                comboBox_ServerList.Items.Clear();
                if (listBox_IP.SelectedItem != null)
                {
                    //将获得的opc server 列表进行枚举，添加进入combobox控件中
                    foreach (string TURN in (Array)OPCManager.ConnectIP(this.listBox_IP.SelectedItem.ToString()))
                    {
                        comboBox_ServerList.Items.Add(TURN);
                    }
                    this.comboBox_ServerList.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("请选择需要连接的IP！");
                }
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message.ToString(), "error");
            }
        }
        /// <summary>
        /// 确定按钮点击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_Right_Click(object sender, EventArgs e)
        {
            if (listBox_IP.SelectedItem != null && treeView_BrowerData.Nodes.Count == 0)
            {
                try
                {
                    OPCManager.ConnectServer(listBox_IP.SelectedItem.ToString(), comboBox_ServerList.Text);
                    OPCManager.OPCAttributeDic[listBox_IP.SelectedItem.ToString()].GetServer();
                    OPCManager.OPCAttributeDic[listBox_IP.SelectedItem.ToString()].GetIPName(listBox_IP.SelectedItem.ToString());
                    TreeNode Root = treeView_BrowerData.Nodes.Add(OPCManager.OPCAttributeDic[this.listBox_IP.SelectedItem.ToString()].Server);
                    Root.Tag = OPCManager.OPCAttributeDic[this.listBox_IP.SelectedItem.ToString()].opcServer;
                    OPCManager.GetOPCBrower(listBox_IP.SelectedItem.ToString());
                    OPCManager.OPCAttributeDic[this.listBox_IP.SelectedItem.ToString()].Brower.MoveToRoot();
                    ShowInTreeView(OPCManager.OPCAttributeDic[this.listBox_IP.SelectedItem.ToString()].Brower, Root);
                }
                catch (Exception err)
                {
                    MessageBox.Show(err.Message.ToString(), "error");
                }
            }
            else
            {
                MessageBox.Show("请断开当前IP的连接！");
            }
        }
        /// <summary>
        /// 将结果显示在框中
        /// </summary>
        /// <param name="brower"></param>
        /// <param name="node"></param>
        private void ShowInTreeView(OPCBrowser brower, TreeNode node)
        {
            TreeNode childNode = null;
            brower.ShowBranches();
            int BranchCount = brower.Count;
            List<string> list = null;
            if (brower.Count > 0)
            //回溯的添加branch
            {
                list = new List<string>();
                foreach (string t in brower)
                    list.Add(t);

                foreach (string branch in list)
                {
                    childNode = new TreeNode(branch);
                    childNode.Tag = brower.GetItemID(branch);
                    node.Nodes.Add(childNode);
                    brower.MoveDown(branch);
                    ShowInTreeView(brower, childNode);
                    brower.MoveUp();

                }
            }
            brower.ShowLeafs();
            int LeafsCount = brower.Count;
            foreach (string leaf in brower)
            {
                childNode = new TreeNode(brower.GetItemID(leaf));
                childNode.Tag = brower.GetItemID(leaf);
                node.Nodes.Add(childNode);
            }
        }
        /// <summary>
        /// 单击TreeView控件组中的节点时触发事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void treeView_BrowerData_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            //所选的数据不为空且不可展开
            if (this.treeView_BrowerData.SelectedNode == null)
                return;
            if (!OPCManager.Instance.IsCorrectFormat(listBox_IP.SelectedItem.ToString(), this.treeView_BrowerData.SelectedNode.Text.ToString()))
                return;
            //设置组的属性
            OPCManager.SetKepserverGrop(listBox_IP.SelectedItem.ToString(), this.comboBox_ProcessingMode.SelectedIndex);
            if (!ListBox_ServerTag.Items.Contains(this.treeView_BrowerData.SelectedNode.Tag))
            {

                ListBox_ServerTag.Items.Add(this.treeView_BrowerData.SelectedNode.Tag);
            }
        }
        /// <summary>
        /// 订阅按钮点击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void button_Read_Click(object sender, EventArgs e)
        {
            string ipname = this.listBox_IP.SelectedItem.ToString();
            List<string> ServerTag = new List<string>();
            for (int i = 0; i < ListBox_ServerTag.Items.Count; i++)
            {
                ServerTag.Add(ListBox_ServerTag.Items[i].ToString());
            }
            IsOPCListExit(ipname, ServerTag);
            if (ListBox_ServerTag.Items.Count != 0)
            {
                listView_DataDisplay.Clear();
                listView_DataDisplay.View = View.Details;
                listView_DataDisplay.Columns.Add("Item ID ", 50, HorizontalAlignment.Left);
                listView_DataDisplay.Columns.Add(" 值 ", 50, HorizontalAlignment.Left);
                listView_DataDisplay.Columns.Add(" Quality ", 50, HorizontalAlignment.Left);
                listView_DataDisplay.Columns.Add("通讯地址", 50, HorizontalAlignment.Left);
                OPCManager.Read(listBox_IP.SelectedItem.ToString(), ListBox_ServerTag.Items, this.comboBox_ProcessingMode.SelectedIndex);
                for (int i = 0; i < ListBox_ServerTag.Items.Count; i++)
                {
                    ListViewItem ll = new ListViewItem();
                    ll.Text = OPCManager.Instance.OPCList[i].Name;
                    ll.SubItems.Add(OPCManager.OPCList[i].Value);
                    ll.SubItems.Add(OPCManager.OPCList[i].Quality);
                    ll.SubItems.Add(OPCManager.OPCList[i].Position.ToString());
                    listView_DataDisplay.Items.Add(ll);
                }
            }
            else
                MessageBox.Show("请确保您选定了需要读取的数据！");
        }
        /// <summary>
        /// 在读取前再次判断列表是否存在某个数据，不存在则删除。
        /// </summary>
        public void IsOPCListExit(string ipname, List<string> opctag)
        {
            foreach (string item in opctag)
            {
                if (!OPCManager.IsContainLeave(ipname, item))
                {
                    ListBox_ServerTag.Items.Remove(item);
                }
            }
        }
        public bool IsOPCExit(string ipname, string opctag)
        {
            if (!OPCManager.IsContainLeave(ipname, opctag))
            {
                return false;
            }
            return true;
        }
        /// <summary>
        /// 断开连接按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_DisConnect_Click(object sender, EventArgs e)
        {
            if (listBox_IP.SelectedIndex == -1)
                return;
            if (OPCManager.Instance.GetOPCServer(listBox_IP.SelectedItem.ToString()) == null || OPCManager.Instance.GetOPCServer(listBox_IP.SelectedItem.ToString()).ServerState != (int)OPCServerState.OPCRunning)
            {
                MessageBox.Show("当前并未取得连接");
            }
            else
            {
                DialogResult result =
                    MessageBox.Show("确认断开与当前服务器的连接吗？", "删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    if (OPCManager.DisConnected(this.listBox_IP.SelectedItem.ToString()) == true)
                    {
                        //OPC检测字典移除IP框中所选的文本
                        OPCManager.OPCServerIPDic.Remove(this.listBox_IP.SelectedItem.ToString());
                        listBox_IP.Items.Remove(listBox_IP.SelectedItem.ToString());
                        //树状视图清空
                        treeView_BrowerData.Nodes.Clear();
                        listView_DataDisplay.Clear();
                        this.ListBox_ServerTag.Items.Clear();
                        //清空combobox1 控件
                        comboBox_ServerList.Text = null;
                        comboBox_ServerList.Items.Clear();
                        MessageBox.Show("断开成功");
                    }
                    else
                    {
                        MessageBox.Show("断开失败");
                    }
                }
                else { return; }
            }
        }
        /// <summary>
        /// 界面打开时的操作
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OPCUI_Load(object sender, EventArgs e)
        {
            if (OPCManager.OPCAttributeDic.Count == 0)
                return;
            //情况二：OPC存储字典不为空，键存在则恢复键
            foreach (string item in OPCManager.OPCAttributeDic.Keys)
            {
                if (OPCManager.OPCAttributeDic[item].opcServer.ServerName != null)
                {
                    this.listBox_IP.Items.Add(item);
                    RefreshAllOPCSet();
                }
                //情况三：OPC存储字典不为空，为读取文件状态，需要将他们重连。
                else
                {
                    OPCManager.Init();
                    this.listBox_IP.Items.Add(item);
                    this.listBox_IP.SelectedItem = item;
                    //将选取的读取方式和服务器名显示，将IP结构展开，读取数据名存入列表
                    comboBox_ServerList.Text = OPCManager.OPCAttributeDic[item].Server.ToString();
                    comboBox_ProcessingMode.SelectedIndex = OPCManager.OPCAttributeDic[item].ProgressMode;
                    button_Right_Click(sender, e);
                    for (int i = 0; i < OPCManager.OPCAttributeDic[item].OPCList.Count; i++)
                    {
                        ListBox_ServerTag.Items.Add(OPCManager.OPCAttributeDic[item].OPCList[i].Name);
                    }
                }
            }
        }
        /// <summary>
        /// 获取当前IP下的读取的OPC点位
        /// </summary>
        public void OPCSignal_Load()
        {
            for (int j = 0; j < OPCManager.OPCAttributeDic[listBox_IP.SelectedItem.ToString()].OPCList.Count; j++)
            {
                ListBox_ServerTag.Items.Add(OPCManager.OPCAttributeDic[listBox_IP.SelectedItem.ToString()].OPCList[j].Name);
            }
        }
        /// <summary>
        ///选择添加时初始化Server
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_Add_Click(object sender, EventArgs e)
        {
            //判断SignalInfoDic字典中是否有该信号名键
            if (OPCManager.OPCAttributeDic.ContainsKey(TextBox_IPAddress.Text.ToString()) || this.listBox_IP.Items.Contains(TextBox_IPAddress.Text.ToString()))
            {
                MessageBox.Show("输入的信号名重复！");
            }
            else
            {
                this.listBox_IP.Items.Add(TextBox_IPAddress.Text.ToString());
                listBox_IP.SelectedItem = TextBox_IPAddress.Text.ToString();
                //初始化OPCServer类
                OPCManager.Init();
            }
        }
        /// <summary>
        /// 当选择的对象发生改变时，需要触发的事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void listBox_IP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox_IP.SelectedIndex == -1)
                return;
            RefreshAllOPCSet();
        }
        public void RefreshAllOPCSet()
        {
            if (CurrentSelectOPC == null || OPCManager.GetOPCServer(CurrentSelectOPC) == null)
            {
                return;
            }
            else if (OPCManager.GetOPCServer(CurrentSelectOPC).ServerName != null)
            {
                //将OPCManager中的对象进行更改
                OPCManager.Init(this.listBox_IP.SelectedItem.ToString());
                //将选取的读取方式和服务器名显示，将IP结构展开，读取数据名存入列表
                OPCManager.OPCAttributeDic[listBox_IP.SelectedItem.ToString()].GetServer();
                comboBox_ServerList.Text = OPCManager.OPCAttributeDic[listBox_IP.SelectedItem.ToString()].Server.ToString();
                comboBox_ProcessingMode.SelectedIndex = OPCManager.OPCAttributeDic[listBox_IP.SelectedItem.ToString()].ProgressMode;
                //清除树型结构表中的所有数据  
                treeView_BrowerData.Controls.Clear();
                treeView_BrowerData.Nodes.Clear();
                TreeNode Root = treeView_BrowerData.Nodes.Add(OPCManager.OPCAttributeDic[this.listBox_IP.SelectedItem.ToString()].Server);
                Root.Tag = OPCManager.OPCAttributeDic[this.listBox_IP.SelectedItem.ToString()].opcServer;
                OPCManager.OPCAttributeDic[this.listBox_IP.SelectedItem.ToString()].SetBrower();
                ShowInTreeView(OPCManager.OPCAttributeDic[this.listBox_IP.SelectedItem.ToString()].Brower, Root);
                OPCSignal_Load();
            }
        }

        [Serializable]
        internal class Expection : Exception
        {
            public Expection()
            {
            }

            public Expection(string message) : base(message)
            {
            }

            public Expection(string message, Exception innerException) : base(message, innerException)
            {
            }

            protected Expection(SerializationInfo info, StreamingContext context) : base(info, context)
            {
            }
        }

        private void comboBox_ServerList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
