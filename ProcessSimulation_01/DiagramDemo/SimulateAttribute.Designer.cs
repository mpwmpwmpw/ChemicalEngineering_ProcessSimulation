namespace DiagramDemo
{
    partial class SimulateAttribute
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
            this.listBox_Units = new System.Windows.Forms.ListBox();
            this.btn_deleteunitprop = new System.Windows.Forms.Button();
            this.groupBox_materiaattribute = new System.Windows.Forms.GroupBox();
            this.btn_addunitprop = new System.Windows.Forms.Button();
            this.btn_clearunitprop = new System.Windows.Forms.Button();
            this.btn_researchprop = new System.Windows.Forms.Button();
            this.btn_quit = new System.Windows.Forms.Button();
            this.button_OK = new System.Windows.Forms.Button();
            this.comboBox_propsql = new System.Windows.Forms.ComboBox();
            this.label_SignalName = new System.Windows.Forms.Label();
            this.textBox_propname = new System.Windows.Forms.TextBox();
            this.comboBox_propslist = new System.Windows.Forms.ComboBox();
            this.label_SignalType = new System.Windows.Forms.Label();
            this.listBox_Props = new System.Windows.Forms.ListBox();
            this.textBox_rate = new System.Windows.Forms.TextBox();
            this.textBox_molemass = new System.Windows.Forms.TextBox();
            this.label_comboBox_SignalOutput = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label_TrigerPeriod = new System.Windows.Forms.Label();
            this.label_SignalUnit = new System.Windows.Forms.Label();
            this.groupBox_normalsetting = new System.Windows.Forms.GroupBox();
            this.comboBox4 = new System.Windows.Forms.ComboBox();
            this.comboBox3 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_setquit = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_setOK = new System.Windows.Forms.Button();
            this.textBox_pressure = new System.Windows.Forms.TextBox();
            this.label_LowerRangeLimitNum = new System.Windows.Forms.Label();
            this.textBox_tempature = new System.Windows.Forms.TextBox();
            this.label_UpperRangeLimitNum = new System.Windows.Forms.Label();
            this.contextMenuStrip_SignalInfoListbox = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.查找引用了该信号的所有信号ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label_Guid = new System.Windows.Forms.Label();
            this.groupBox_PropAttribute = new System.Windows.Forms.GroupBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.button_propattributeright = new System.Windows.Forms.Button();
            this.button_propattributequit = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.comboBox_later = new System.Windows.Forms.ComboBox();
            this.comboBox_form = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.button_Userdefined = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox_materiaattribute.SuspendLayout();
            this.groupBox_normalsetting.SuspendLayout();
            this.contextMenuStrip_SignalInfoListbox.SuspendLayout();
            this.groupBox_PropAttribute.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBox_Units
            // 
            this.listBox_Units.FormattingEnabled = true;
            this.listBox_Units.ItemHeight = 12;
            this.listBox_Units.Location = new System.Drawing.Point(12, 62);
            this.listBox_Units.Name = "listBox_Units";
            this.listBox_Units.Size = new System.Drawing.Size(134, 208);
            this.listBox_Units.TabIndex = 0;
            this.listBox_Units.SelectedIndexChanged += new System.EventHandler(this.listBox_Units_SelectedIndexChanged);
            // 
            // btn_deleteunitprop
            // 
            this.btn_deleteunitprop.Location = new System.Drawing.Point(195, 55);
            this.btn_deleteunitprop.Name = "btn_deleteunitprop";
            this.btn_deleteunitprop.Size = new System.Drawing.Size(77, 23);
            this.btn_deleteunitprop.TabIndex = 7;
            this.btn_deleteunitprop.Text = "删除";
            this.btn_deleteunitprop.UseVisualStyleBackColor = true;
            this.btn_deleteunitprop.Click += new System.EventHandler(this.btn_DeleteProps_Click);
            // 
            // groupBox_materiaattribute
            // 
            this.groupBox_materiaattribute.Controls.Add(this.btn_addunitprop);
            this.groupBox_materiaattribute.Controls.Add(this.btn_clearunitprop);
            this.groupBox_materiaattribute.Controls.Add(this.btn_deleteunitprop);
            this.groupBox_materiaattribute.Controls.Add(this.btn_researchprop);
            this.groupBox_materiaattribute.Controls.Add(this.btn_quit);
            this.groupBox_materiaattribute.Controls.Add(this.button_OK);
            this.groupBox_materiaattribute.Controls.Add(this.comboBox_propsql);
            this.groupBox_materiaattribute.Controls.Add(this.label_SignalName);
            this.groupBox_materiaattribute.Controls.Add(this.textBox_propname);
            this.groupBox_materiaattribute.Controls.Add(this.comboBox_propslist);
            this.groupBox_materiaattribute.Controls.Add(this.label_SignalType);
            this.groupBox_materiaattribute.Controls.Add(this.listBox_Props);
            this.groupBox_materiaattribute.Location = new System.Drawing.Point(155, 42);
            this.groupBox_materiaattribute.Name = "groupBox_materiaattribute";
            this.groupBox_materiaattribute.Size = new System.Drawing.Size(555, 113);
            this.groupBox_materiaattribute.TabIndex = 8;
            this.groupBox_materiaattribute.TabStop = false;
            this.groupBox_materiaattribute.Text = "物质设置";
            // 
            // btn_addunitprop
            // 
            this.btn_addunitprop.Location = new System.Drawing.Point(195, 26);
            this.btn_addunitprop.Name = "btn_addunitprop";
            this.btn_addunitprop.Size = new System.Drawing.Size(77, 23);
            this.btn_addunitprop.TabIndex = 29;
            this.btn_addunitprop.Text = "添加";
            this.btn_addunitprop.UseVisualStyleBackColor = true;
            this.btn_addunitprop.Click += new System.EventHandler(this.btn_AddProps_Click);
            // 
            // btn_clearunitprop
            // 
            this.btn_clearunitprop.Location = new System.Drawing.Point(195, 84);
            this.btn_clearunitprop.Name = "btn_clearunitprop";
            this.btn_clearunitprop.Size = new System.Drawing.Size(77, 23);
            this.btn_clearunitprop.TabIndex = 9;
            this.btn_clearunitprop.Text = "清除";
            this.btn_clearunitprop.UseVisualStyleBackColor = true;
            this.btn_clearunitprop.Click += new System.EventHandler(this.btn_ClearProps_Click);
            // 
            // btn_researchprop
            // 
            this.btn_researchprop.Location = new System.Drawing.Point(5, 52);
            this.btn_researchprop.Name = "btn_researchprop";
            this.btn_researchprop.Size = new System.Drawing.Size(75, 23);
            this.btn_researchprop.TabIndex = 32;
            this.btn_researchprop.Text = "查找物质";
            this.btn_researchprop.UseVisualStyleBackColor = true;
            // 
            // btn_quit
            // 
            this.btn_quit.Location = new System.Drawing.Point(460, 25);
            this.btn_quit.Name = "btn_quit";
            this.btn_quit.Size = new System.Drawing.Size(89, 23);
            this.btn_quit.TabIndex = 40;
            this.btn_quit.Text = "取消";
            this.btn_quit.UseVisualStyleBackColor = true;
            this.btn_quit.Click += new System.EventHandler(this.btn_quit_Click);
            // 
            // button_OK
            // 
            this.button_OK.Location = new System.Drawing.Point(460, 84);
            this.button_OK.Name = "button_OK";
            this.button_OK.Size = new System.Drawing.Size(89, 23);
            this.button_OK.TabIndex = 26;
            this.button_OK.Text = "确认";
            this.button_OK.UseVisualStyleBackColor = true;
            this.button_OK.Click += new System.EventHandler(this.button_Right_Click);
            // 
            // comboBox_propsql
            // 
            this.comboBox_propsql.FormattingEnabled = true;
            this.comboBox_propsql.Items.AddRange(new object[] {
            "CoolProps(PropsSI)",
            "CoolProps(HAPropsSI)",
            "PropsDataBase(PR)",
            "PropsDataBase(SRK)"});
            this.comboBox_propsql.Location = new System.Drawing.Point(86, 28);
            this.comboBox_propsql.Name = "comboBox_propsql";
            this.comboBox_propsql.Size = new System.Drawing.Size(89, 20);
            this.comboBox_propsql.TabIndex = 31;
            // 
            // label_SignalName
            // 
            this.label_SignalName.AutoSize = true;
            this.label_SignalName.Location = new System.Drawing.Point(27, 31);
            this.label_SignalName.Name = "label_SignalName";
            this.label_SignalName.Size = new System.Drawing.Size(53, 12);
            this.label_SignalName.TabIndex = 0;
            this.label_SignalName.Text = "物性库：";
            // 
            // textBox_propname
            // 
            this.textBox_propname.Location = new System.Drawing.Point(86, 54);
            this.textBox_propname.Name = "textBox_propname";
            this.textBox_propname.Size = new System.Drawing.Size(89, 21);
            this.textBox_propname.TabIndex = 9;
            // 
            // comboBox_propslist
            // 
            this.comboBox_propslist.FormattingEnabled = true;
            this.comboBox_propslist.Location = new System.Drawing.Point(86, 81);
            this.comboBox_propslist.Name = "comboBox_propslist";
            this.comboBox_propslist.Size = new System.Drawing.Size(89, 20);
            this.comboBox_propslist.TabIndex = 9;
            // 
            // label_SignalType
            // 
            this.label_SignalType.AutoSize = true;
            this.label_SignalType.Location = new System.Drawing.Point(39, 84);
            this.label_SignalType.Name = "label_SignalType";
            this.label_SignalType.Size = new System.Drawing.Size(41, 12);
            this.label_SignalType.TabIndex = 2;
            this.label_SignalType.Text = "物质：";
            // 
            // listBox_Props
            // 
            this.listBox_Props.FormattingEnabled = true;
            this.listBox_Props.ItemHeight = 12;
            this.listBox_Props.Location = new System.Drawing.Point(285, 19);
            this.listBox_Props.Name = "listBox_Props";
            this.listBox_Props.Size = new System.Drawing.Size(155, 88);
            this.listBox_Props.TabIndex = 28;
            this.listBox_Props.SelectedIndexChanged += new System.EventHandler(this.listBox_Props_SelectedIndexChanged);
            // 
            // textBox_rate
            // 
            this.textBox_rate.Location = new System.Drawing.Point(85, 47);
            this.textBox_rate.Name = "textBox_rate";
            this.textBox_rate.Size = new System.Drawing.Size(89, 21);
            this.textBox_rate.TabIndex = 34;
            // 
            // textBox_molemass
            // 
            this.textBox_molemass.Location = new System.Drawing.Point(85, 20);
            this.textBox_molemass.Name = "textBox_molemass";
            this.textBox_molemass.Size = new System.Drawing.Size(89, 21);
            this.textBox_molemass.TabIndex = 33;
            // 
            // label_comboBox_SignalOutput
            // 
            this.label_comboBox_SignalOutput.AutoSize = true;
            this.label_comboBox_SignalOutput.Location = new System.Drawing.Point(193, 52);
            this.label_comboBox_SignalOutput.Name = "label_comboBox_SignalOutput";
            this.label_comboBox_SignalOutput.Size = new System.Drawing.Size(65, 12);
            this.label_comboBox_SignalOutput.TabIndex = 14;
            this.label_comboBox_SignalOutput.Text = "流速单位：";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(193, 23);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(65, 12);
            this.label11.TabIndex = 13;
            this.label11.Text = "质量单位：";
            // 
            // label_TrigerPeriod
            // 
            this.label_TrigerPeriod.AutoSize = true;
            this.label_TrigerPeriod.Location = new System.Drawing.Point(38, 50);
            this.label_TrigerPeriod.Name = "label_TrigerPeriod";
            this.label_TrigerPeriod.Size = new System.Drawing.Size(41, 12);
            this.label_TrigerPeriod.TabIndex = 9;
            this.label_TrigerPeriod.Text = "流速：";
            // 
            // label_SignalUnit
            // 
            this.label_SignalUnit.AutoSize = true;
            this.label_SignalUnit.Location = new System.Drawing.Point(38, 26);
            this.label_SignalUnit.Name = "label_SignalUnit";
            this.label_SignalUnit.Size = new System.Drawing.Size(41, 12);
            this.label_SignalUnit.TabIndex = 4;
            this.label_SignalUnit.Text = "质量：";
            // 
            // groupBox_normalsetting
            // 
            this.groupBox_normalsetting.Controls.Add(this.comboBox4);
            this.groupBox_normalsetting.Controls.Add(this.comboBox3);
            this.groupBox_normalsetting.Controls.Add(this.label2);
            this.groupBox_normalsetting.Controls.Add(this.btn_setquit);
            this.groupBox_normalsetting.Controls.Add(this.label5);
            this.groupBox_normalsetting.Controls.Add(this.btn_setOK);
            this.groupBox_normalsetting.Controls.Add(this.textBox_pressure);
            this.groupBox_normalsetting.Controls.Add(this.label_LowerRangeLimitNum);
            this.groupBox_normalsetting.Controls.Add(this.textBox_tempature);
            this.groupBox_normalsetting.Controls.Add(this.label_UpperRangeLimitNum);
            this.groupBox_normalsetting.Location = new System.Drawing.Point(155, 243);
            this.groupBox_normalsetting.Name = "groupBox_normalsetting";
            this.groupBox_normalsetting.Size = new System.Drawing.Size(555, 70);
            this.groupBox_normalsetting.TabIndex = 20;
            this.groupBox_normalsetting.TabStop = false;
            this.groupBox_normalsetting.Text = "流股属性";
            // 
            // comboBox4
            // 
            this.comboBox4.FormattingEnabled = true;
            this.comboBox4.Items.AddRange(new object[] {
            "Pa",
            "Pascal"});
            this.comboBox4.Location = new System.Drawing.Point(285, 44);
            this.comboBox4.Name = "comboBox4";
            this.comboBox4.Size = new System.Drawing.Size(89, 20);
            this.comboBox4.TabIndex = 46;
            // 
            // comboBox3
            // 
            this.comboBox3.FormattingEnabled = true;
            this.comboBox3.Items.AddRange(new object[] {
            "K",
            "℃"});
            this.comboBox3.Location = new System.Drawing.Point(285, 18);
            this.comboBox3.Name = "comboBox3";
            this.comboBox3.Size = new System.Drawing.Size(89, 20);
            this.comboBox3.TabIndex = 45;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(193, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 35;
            this.label2.Text = "温度单位：";
            // 
            // btn_setquit
            // 
            this.btn_setquit.Location = new System.Drawing.Point(460, 16);
            this.btn_setquit.Name = "btn_setquit";
            this.btn_setquit.Size = new System.Drawing.Size(89, 23);
            this.btn_setquit.TabIndex = 35;
            this.btn_setquit.Text = "取消";
            this.btn_setquit.UseVisualStyleBackColor = true;
            this.btn_setquit.Click += new System.EventHandler(this.btn_setquit_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(193, 47);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 12);
            this.label5.TabIndex = 37;
            this.label5.Text = "压力单位：";
            // 
            // btn_setOK
            // 
            this.btn_setOK.Location = new System.Drawing.Point(460, 42);
            this.btn_setOK.Name = "btn_setOK";
            this.btn_setOK.Size = new System.Drawing.Size(89, 23);
            this.btn_setOK.TabIndex = 34;
            this.btn_setOK.Text = "确认";
            this.btn_setOK.UseVisualStyleBackColor = true;
            this.btn_setOK.Click += new System.EventHandler(this.btn_setOK_Click);
            // 
            // textBox_pressure
            // 
            this.textBox_pressure.Location = new System.Drawing.Point(86, 44);
            this.textBox_pressure.Name = "textBox_pressure";
            this.textBox_pressure.Size = new System.Drawing.Size(89, 21);
            this.textBox_pressure.TabIndex = 7;
            // 
            // label_LowerRangeLimitNum
            // 
            this.label_LowerRangeLimitNum.AutoSize = true;
            this.label_LowerRangeLimitNum.Location = new System.Drawing.Point(39, 47);
            this.label_LowerRangeLimitNum.Name = "label_LowerRangeLimitNum";
            this.label_LowerRangeLimitNum.Size = new System.Drawing.Size(41, 12);
            this.label_LowerRangeLimitNum.TabIndex = 2;
            this.label_LowerRangeLimitNum.Text = "压力：";
            // 
            // textBox_tempature
            // 
            this.textBox_tempature.Location = new System.Drawing.Point(86, 18);
            this.textBox_tempature.Name = "textBox_tempature";
            this.textBox_tempature.Size = new System.Drawing.Size(89, 21);
            this.textBox_tempature.TabIndex = 1;
            // 
            // label_UpperRangeLimitNum
            // 
            this.label_UpperRangeLimitNum.AutoSize = true;
            this.label_UpperRangeLimitNum.Location = new System.Drawing.Point(39, 21);
            this.label_UpperRangeLimitNum.Name = "label_UpperRangeLimitNum";
            this.label_UpperRangeLimitNum.Size = new System.Drawing.Size(41, 12);
            this.label_UpperRangeLimitNum.TabIndex = 0;
            this.label_UpperRangeLimitNum.Text = "温度：";
            // 
            // contextMenuStrip_SignalInfoListbox
            // 
            this.contextMenuStrip_SignalInfoListbox.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.查找引用了该信号的所有信号ToolStripMenuItem});
            this.contextMenuStrip_SignalInfoListbox.Name = "contextMenuStrip_SignalInfoListbox";
            this.contextMenuStrip_SignalInfoListbox.Size = new System.Drawing.Size(233, 26);
            // 
            // 查找引用了该信号的所有信号ToolStripMenuItem
            // 
            this.查找引用了该信号的所有信号ToolStripMenuItem.Name = "查找引用了该信号的所有信号ToolStripMenuItem";
            this.查找引用了该信号的所有信号ToolStripMenuItem.Size = new System.Drawing.Size(232, 22);
            this.查找引用了该信号的所有信号ToolStripMenuItem.Text = "查找引用了该信号的所有信号";
            // 
            // label_Guid
            // 
            this.label_Guid.AutoSize = true;
            this.label_Guid.Location = new System.Drawing.Point(12, 42);
            this.label_Guid.Name = "label_Guid";
            this.label_Guid.Size = new System.Drawing.Size(41, 12);
            this.label_Guid.TabIndex = 33;
            this.label_Guid.Text = "Guid值";
            // 
            // groupBox_PropAttribute
            // 
            this.groupBox_PropAttribute.Controls.Add(this.comboBox2);
            this.groupBox_PropAttribute.Controls.Add(this.comboBox1);
            this.groupBox_PropAttribute.Controls.Add(this.button_propattributeright);
            this.groupBox_PropAttribute.Controls.Add(this.button_propattributequit);
            this.groupBox_PropAttribute.Controls.Add(this.textBox_rate);
            this.groupBox_PropAttribute.Controls.Add(this.label_SignalUnit);
            this.groupBox_PropAttribute.Controls.Add(this.textBox_molemass);
            this.groupBox_PropAttribute.Controls.Add(this.label_TrigerPeriod);
            this.groupBox_PropAttribute.Controls.Add(this.label11);
            this.groupBox_PropAttribute.Controls.Add(this.label_comboBox_SignalOutput);
            this.groupBox_PropAttribute.Location = new System.Drawing.Point(155, 163);
            this.groupBox_PropAttribute.Name = "groupBox_PropAttribute";
            this.groupBox_PropAttribute.Size = new System.Drawing.Size(555, 74);
            this.groupBox_PropAttribute.TabIndex = 41;
            this.groupBox_PropAttribute.TabStop = false;
            this.groupBox_PropAttribute.Text = "物质属性";
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Items.AddRange(new object[] {
            "kg/s",
            "L/min",
            "g/s",
            "kg/min",
            "kg/h"});
            this.comboBox2.Location = new System.Drawing.Point(285, 47);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(89, 20);
            this.comboBox2.TabIndex = 44;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "kg",
            "g"});
            this.comboBox1.Location = new System.Drawing.Point(285, 20);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(89, 20);
            this.comboBox1.TabIndex = 41;
            // 
            // button_propattributeright
            // 
            this.button_propattributeright.Location = new System.Drawing.Point(460, 47);
            this.button_propattributeright.Name = "button_propattributeright";
            this.button_propattributeright.Size = new System.Drawing.Size(89, 23);
            this.button_propattributeright.TabIndex = 43;
            this.button_propattributeright.Text = "确认";
            this.button_propattributeright.UseVisualStyleBackColor = true;
            this.button_propattributeright.Click += new System.EventHandler(this.button_propattributeright_Click);
            // 
            // button_propattributequit
            // 
            this.button_propattributequit.Location = new System.Drawing.Point(460, 18);
            this.button_propattributequit.Name = "button_propattributequit";
            this.button_propattributequit.Size = new System.Drawing.Size(89, 23);
            this.button_propattributequit.TabIndex = 42;
            this.button_propattributequit.Text = "取消";
            this.button_propattributequit.UseVisualStyleBackColor = true;
            this.button_propattributequit.Click += new System.EventHandler(this.button_propattributequit_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.comboBox_later);
            this.groupBox1.Controls.Add(this.comboBox_form);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Location = new System.Drawing.Point(12, 319);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(698, 54);
            this.groupBox1.TabIndex = 33;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "模块属性";
            // 
            // comboBox_later
            // 
            this.comboBox_later.FormattingEnabled = true;
            this.comboBox_later.Location = new System.Drawing.Point(478, 20);
            this.comboBox_later.Name = "comboBox_later";
            this.comboBox_later.Size = new System.Drawing.Size(106, 20);
            this.comboBox_later.TabIndex = 49;
            // 
            // comboBox_form
            // 
            this.comboBox_form.FormattingEnabled = true;
            this.comboBox_form.Location = new System.Drawing.Point(274, 20);
            this.comboBox_form.Name = "comboBox_form";
            this.comboBox_form.Size = new System.Drawing.Size(98, 20);
            this.comboBox_form.TabIndex = 48;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(217, 23);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(41, 12);
            this.label8.TabIndex = 45;
            this.label8.Text = "前溯：";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(415, 23);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 12);
            this.label7.TabIndex = 44;
            this.label7.Text = "后置：";
            // 
            // button_Userdefined
            // 
            this.button_Userdefined.Location = new System.Drawing.Point(12, 285);
            this.button_Userdefined.Name = "button_Userdefined";
            this.button_Userdefined.Size = new System.Drawing.Size(130, 23);
            this.button_Userdefined.TabIndex = 44;
            this.button_Userdefined.Text = "扩展编码";
            this.button_Userdefined.UseVisualStyleBackColor = true;
            this.button_Userdefined.Click += new System.EventHandler(this.button_Userdefined_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(134, 23);
            this.button1.TabIndex = 45;
            this.button1.Text = "属性文件读取";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // SimulateAttribute
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(723, 380);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button_Userdefined);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox_PropAttribute);
            this.Controls.Add(this.label_Guid);
            this.Controls.Add(this.groupBox_normalsetting);
            this.Controls.Add(this.groupBox_materiaattribute);
            this.Controls.Add(this.listBox_Units);
            this.Name = "SimulateAttribute";
            this.Text = "信号设置";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.SimulateAttribute_FormClosed);
            this.Load += new System.EventHandler(this.SimulateAttribute_Load);
            this.groupBox_materiaattribute.ResumeLayout(false);
            this.groupBox_materiaattribute.PerformLayout();
            this.groupBox_normalsetting.ResumeLayout(false);
            this.groupBox_normalsetting.PerformLayout();
            this.contextMenuStrip_SignalInfoListbox.ResumeLayout(false);
            this.groupBox_PropAttribute.ResumeLayout(false);
            this.groupBox_PropAttribute.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox_Units;
        private System.Windows.Forms.Button btn_deleteunitprop;
        private System.Windows.Forms.GroupBox groupBox_materiaattribute;
        private System.Windows.Forms.Label label_SignalUnit;
        private System.Windows.Forms.Label label_SignalType;
        private System.Windows.Forms.Label label_SignalName;
        private System.Windows.Forms.TextBox textBox_propname;
        private System.Windows.Forms.Label label_TrigerPeriod;
        private System.Windows.Forms.ComboBox comboBox_propslist;
        private System.Windows.Forms.Label label_comboBox_SignalOutput;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btn_clearunitprop;
        private System.Windows.Forms.GroupBox groupBox_normalsetting;
        private System.Windows.Forms.TextBox textBox_pressure;
        private System.Windows.Forms.Label label_LowerRangeLimitNum;
        private System.Windows.Forms.TextBox textBox_tempature;
        private System.Windows.Forms.Label label_UpperRangeLimitNum;
        private System.Windows.Forms.Button button_OK;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_SignalInfoListbox;
        private System.Windows.Forms.ToolStripMenuItem 查找引用了该信号的所有信号ToolStripMenuItem;
        private System.Windows.Forms.ListBox listBox_Props;
        private System.Windows.Forms.Button btn_addunitprop;
        private System.Windows.Forms.TextBox textBox_rate;
        private System.Windows.Forms.TextBox textBox_molemass;
        private System.Windows.Forms.ComboBox comboBox_propsql;
        private System.Windows.Forms.Button btn_researchprop;
        private System.Windows.Forms.Label label_Guid;
        private System.Windows.Forms.Button btn_setquit;
        private System.Windows.Forms.Button btn_setOK;
        private System.Windows.Forms.Button btn_quit;
        private System.Windows.Forms.GroupBox groupBox_PropAttribute;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button_propattributeright;
        private System.Windows.Forms.Button button_propattributequit;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button_Userdefined;
        private System.Windows.Forms.ComboBox comboBox_later;
        private System.Windows.Forms.ComboBox comboBox_form;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox comboBox4;
        private System.Windows.Forms.ComboBox comboBox3;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}