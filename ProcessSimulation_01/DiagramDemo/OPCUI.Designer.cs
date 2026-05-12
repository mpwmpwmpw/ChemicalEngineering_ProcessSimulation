namespace DiagramDemo
{
    partial class OPCUI
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.treeView_BrowerData = new System.Windows.Forms.TreeView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.comboBox_FontSize = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBox_ProcessingMode = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.button_Connect = new System.Windows.Forms.Button();
            this.button_Read = new System.Windows.Forms.Button();
            this.button_Add = new System.Windows.Forms.Button();
            this.listBox_IP = new System.Windows.Forms.ListBox();
            this.button_DisConnect = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.listView_DataDisplay = new System.Windows.Forms.ListView();
            this.comboBox_ServerList = new System.Windows.Forms.ComboBox();
            this.ListBox_ServerTag = new System.Windows.Forms.ListBox();
            this.button_Connent = new System.Windows.Forms.Button();
            this.TextBox_IPAddress = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.treeView_BrowerData);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.button_Add);
            this.panel1.Controls.Add(this.listBox_IP);
            this.panel1.Controls.Add(this.button_DisConnect);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.listView_DataDisplay);
            this.panel1.Controls.Add(this.comboBox_ServerList);
            this.panel1.Controls.Add(this.ListBox_ServerTag);
            this.panel1.Controls.Add(this.button_Connent);
            this.panel1.Controls.Add(this.TextBox_IPAddress);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1219, 519);
            this.panel1.TabIndex = 43;
            // 
            // treeView_BrowerData
            // 
            this.treeView_BrowerData.Location = new System.Drawing.Point(196, 25);
            this.treeView_BrowerData.Name = "treeView_BrowerData";
            this.treeView_BrowerData.Size = new System.Drawing.Size(371, 484);
            this.treeView_BrowerData.TabIndex = 55;
            this.treeView_BrowerData.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeView_BrowerData_NodeMouseClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.comboBox_FontSize);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.comboBox_ProcessingMode);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.button_Connect);
            this.groupBox1.Controls.Add(this.button_Read);
            this.groupBox1.Location = new System.Drawing.Point(14, 320);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(135, 164);
            this.groupBox1.TabIndex = 54;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "数据操作";
            // 
            // comboBox_FontSize
            // 
            this.comboBox_FontSize.FormattingEnabled = true;
            this.comboBox_FontSize.Items.AddRange(new object[] {
            "10",
            "12",
            "14",
            "16",
            "18",
            "20"});
            this.comboBox_FontSize.Location = new System.Drawing.Point(6, 71);
            this.comboBox_FontSize.Name = "comboBox_FontSize";
            this.comboBox_FontSize.Size = new System.Drawing.Size(117, 20);
            this.comboBox_FontSize.TabIndex = 36;
            this.comboBox_FontSize.SelectedIndexChanged += new System.EventHandler(this.comboBox_FontSize_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 56);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 12);
            this.label4.TabIndex = 37;
            this.label4.Text = "字体大小";
            // 
            // comboBox_ProcessingMode
            // 
            this.comboBox_ProcessingMode.FormattingEnabled = true;
            this.comboBox_ProcessingMode.Items.AddRange(new object[] {
            "即时同步读取",
            "即时异步读取",
            "触发订阅读取"});
            this.comboBox_ProcessingMode.Location = new System.Drawing.Point(6, 33);
            this.comboBox_ProcessingMode.Name = "comboBox_ProcessingMode";
            this.comboBox_ProcessingMode.Size = new System.Drawing.Size(117, 20);
            this.comboBox_ProcessingMode.TabIndex = 34;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 35;
            this.label5.Text = "处理方式";
            // 
            // button_Connect
            // 
            this.button_Connect.Location = new System.Drawing.Point(6, 97);
            this.button_Connect.Name = "button_Connect";
            this.button_Connect.Size = new System.Drawing.Size(117, 23);
            this.button_Connect.TabIndex = 23;
            this.button_Connect.Text = "获取服务器结点";
            this.button_Connect.UseVisualStyleBackColor = true;
            this.button_Connect.Click += new System.EventHandler(this.button_Right_Click);
            // 
            // button_Read
            // 
            this.button_Read.Location = new System.Drawing.Point(6, 126);
            this.button_Read.Name = "button_Read";
            this.button_Read.Size = new System.Drawing.Size(117, 23);
            this.button_Read.TabIndex = 9;
            this.button_Read.Text = "读取结点数据";
            this.button_Read.UseVisualStyleBackColor = true;
            this.button_Read.Click += new System.EventHandler(this.button_Read_Click);
            // 
            // button_Add
            // 
            this.button_Add.Location = new System.Drawing.Point(131, 25);
            this.button_Add.Name = "button_Add";
            this.button_Add.Size = new System.Drawing.Size(59, 23);
            this.button_Add.TabIndex = 53;
            this.button_Add.Text = "添加";
            this.button_Add.UseVisualStyleBackColor = true;
            this.button_Add.Click += new System.EventHandler(this.button_Add_Click);
            // 
            // listBox_IP
            // 
            this.listBox_IP.FormattingEnabled = true;
            this.listBox_IP.ItemHeight = 12;
            this.listBox_IP.Location = new System.Drawing.Point(14, 61);
            this.listBox_IP.Name = "listBox_IP";
            this.listBox_IP.Size = new System.Drawing.Size(176, 184);
            this.listBox_IP.TabIndex = 52;
            this.listBox_IP.SelectedIndexChanged += new System.EventHandler(this.listBox_IP_SelectedIndexChanged);
            // 
            // button_DisConnect
            // 
            this.button_DisConnect.Location = new System.Drawing.Point(95, 253);
            this.button_DisConnect.Name = "button_DisConnect";
            this.button_DisConnect.Size = new System.Drawing.Size(95, 23);
            this.button_DisConnect.TabIndex = 51;
            this.button_DisConnect.Text = "断开连接";
            this.button_DisConnect.UseVisualStyleBackColor = true;
            this.button_DisConnect.Click += new System.EventHandler(this.button_DisConnect_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(763, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 12);
            this.label3.TabIndex = 50;
            this.label3.Text = "订阅数据";
            // 
            // listView_DataDisplay
            // 
            this.listView_DataDisplay.HideSelection = false;
            this.listView_DataDisplay.Location = new System.Drawing.Point(765, 25);
            this.listView_DataDisplay.Name = "listView_DataDisplay";
            this.listView_DataDisplay.Size = new System.Drawing.Size(441, 484);
            this.listView_DataDisplay.TabIndex = 49;
            this.listView_DataDisplay.UseCompatibleStateImageBehavior = false;
            // 
            // comboBox_ServerList
            // 
            this.comboBox_ServerList.FormattingEnabled = true;
            this.comboBox_ServerList.Location = new System.Drawing.Point(14, 294);
            this.comboBox_ServerList.Name = "comboBox_ServerList";
            this.comboBox_ServerList.Size = new System.Drawing.Size(176, 20);
            this.comboBox_ServerList.TabIndex = 48;
            this.comboBox_ServerList.SelectedIndexChanged += new System.EventHandler(this.comboBox_ServerList_SelectedIndexChanged);
            // 
            // ListBox_ServerTag
            // 
            this.ListBox_ServerTag.FormattingEnabled = true;
            this.ListBox_ServerTag.HorizontalScrollbar = true;
            this.ListBox_ServerTag.ItemHeight = 12;
            this.ListBox_ServerTag.Location = new System.Drawing.Point(573, 25);
            this.ListBox_ServerTag.Name = "ListBox_ServerTag";
            this.ListBox_ServerTag.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ListBox_ServerTag.Size = new System.Drawing.Size(186, 484);
            this.ListBox_ServerTag.TabIndex = 47;
            // 
            // button_Connent
            // 
            this.button_Connent.Location = new System.Drawing.Point(14, 253);
            this.button_Connent.Name = "button_Connent";
            this.button_Connent.Size = new System.Drawing.Size(75, 23);
            this.button_Connent.TabIndex = 46;
            this.button_Connent.Text = "连接";
            this.button_Connent.UseVisualStyleBackColor = true;
            this.button_Connent.Click += new System.EventHandler(this.button_Connent_Click);
            // 
            // TextBox_IPAddress
            // 
            this.TextBox_IPAddress.Location = new System.Drawing.Point(14, 27);
            this.TextBox_IPAddress.Name = "TextBox_IPAddress";
            this.TextBox_IPAddress.Size = new System.Drawing.Size(111, 21);
            this.TextBox_IPAddress.TabIndex = 45;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 44;
            this.label2.Text = "当前IP地址";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 279);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 43;
            this.label1.Text = "服务器列表";
            // 
            // OPCUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1238, 555);
            this.Controls.Add(this.panel1);
            this.Name = "OPCUI";
            this.Text = "通讯设置";
            this.Load += new System.EventHandler(this.OPCUI_Load);
            this.Resize += new System.EventHandler(this.OPCUI_Resize);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TreeView treeView_BrowerData;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox comboBox_ProcessingMode;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button_Connect;
        private System.Windows.Forms.Button button_Read;
        private System.Windows.Forms.Button button_Add;
        private System.Windows.Forms.ListBox listBox_IP;
        private System.Windows.Forms.Button button_DisConnect;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListView listView_DataDisplay;
        private System.Windows.Forms.ComboBox comboBox_ServerList;
        private System.Windows.Forms.ListBox ListBox_ServerTag;
        private System.Windows.Forms.Button button_Connent;
        private System.Windows.Forms.TextBox TextBox_IPAddress;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox_FontSize;
        private System.Windows.Forms.Label label4;
    }
}
