using System;
using System.Collections.Generic;
using DiagramDemo.BLL;
using System.Windows.Forms;
using DiagramDemoModel;
using DiagramDemo.Compressor;
using DiagramDemo.CSTR;

namespace DiagramDemo
{
    public partial class SimulateAttribute : Form
    {
        public SimulateAttribute()
        {
            InitializeComponent();
            comboBox_propsql.SelectedIndex = 0;
        }
        //定义一个临时字典，Key值用于存储模块的Guid值，Value值用于存储反应器属性Model
        public Dictionary<string, UnitsInfo> tempUnitsInfoDic = new Dictionary<string, UnitsInfo>();
        #region 界面初始化
        private void SimulateAttribute_Load(object sender, EventArgs e)
        {
            tempUnitsInfoDic = new Dictionary<string, UnitsInfo>(ThermoPackageManager.Instance.FinalUnitsInfoDic);
            //再次打开时，数据绑定      
            foreach(string i in tempUnitsInfoDic.Keys)
            {
                listBox_Units.Items.Add(tempUnitsInfoDic[i].Text);
            }
            listBox_Units.SelectedIndex = 0;
            UnitsBindingChangeableContext();
            //物质选择框数据绑定枚举类型
            comboBox_propslist.DataSource = System.Enum.GetNames(typeof(SharpFluids.FluidList));
        }
        private void SimulateAttribute_FormClosed(object sender, FormClosedEventArgs e)
        {
            // 将临时存储字典置空
            tempUnitsInfoDic = null;
            if (MessageBox.Show("是否保存当前工程文件", "提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    // 弹出文件选择对话框让用户选择存储位置
                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "JSON files (*.json)|*.json";
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        // 获取文件路径
                        string fileFullPath = saveFileDialog.FileName;
                        //保存文件
                        FileManager.Instance.savetofile(fileFullPath, ThermoPackageManager.Instance.FinalUnitsInfoDic);
                    }
                    MessageBox.Show("保存成功");
                }
                catch
                {
                    MessageBox.Show("保存失败");
                }
            }
            else
            {
                ThermoPackageManager.Instance.FinalUnitsInfoDic.Clear();
                ThermoPackageManager.Instance.NameToGuid.Clear();
            }

        }
        #endregion
        #region 物质设置

        private void btn_DeleteProps_Click(object sender, EventArgs e)
        {
            if (this.listBox_Units.SelectedItem == null || !(tempUnitsInfoDic.ContainsKey(label_Guid.Text.ToString()))|| listBox_Props.SelectedItem == null)
            {
                return;
            }
            tempUnitsInfoDic[listBox_Units.SelectedItem.ToString()].Materials.Remove(tempUnitsInfoDic[listBox_Units.SelectedItem.ToString()].Materials[listBox_Props.SelectedIndex]);
            //刷新物质相关
            UnitsPropsBindingChangeableContext();
            PropAttributeBindingChangeableContext();
        }
        //只有在模块选择为流股时才允许物质添加

        private void btn_AddProps_Click(object sender, EventArgs e)
        {
            //将物质添加进Unit模块字典中  
            if (this.listBox_Units.SelectedItem == null || !tempUnitsInfoDic.ContainsKey(label_Guid.Text)|| comboBox_propslist.SelectedItem == null)
            {
                return;
            }
            MaterialsPackage ll = new MaterialsPackage();
            ll.Name = comboBox_propslist.Text.ToString();
            ll.index = comboBox_propslist.SelectedIndex;
            if(textBox_molemass.Text!=string.Empty&& textBox_rate.Text != string.Empty)
            {
                ll.Mole = Convert.ToDouble(this.textBox_molemass.Text);
                ll.Rate = Convert.ToDouble(this.textBox_rate.Text);
            }
            tempUnitsInfoDic[label_Guid.Text].Materials.Add(ll);
            //刷新物质相关
            UnitsPropsBindingChangeableContext();
            PropAttributeBindingChangeableContext();
        }

        private void btn_ClearProps_Click(object sender, EventArgs e)
        {
            tempUnitsInfoDic[label_Guid.Text].Materials.Clear();
            //刷新物质相关
            UnitsPropsBindingChangeableContext();
            PropAttributeBindingChangeableContext();
        }
        private void button_propattributeright_Click(object sender, EventArgs e)
        {
            DialogResult result =
               MessageBox.Show("确定物质属性设置吗？", "确认设置", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes&& listBox_Props.SelectedItem != null)
            {
                //将过渡字典赋值给模块的模块字典
                tempUnitsInfoDic[label_Guid.Text].Materials[listBox_Props.SelectedIndex].Mole = Convert.ToDouble(textBox_molemass.Text);
                tempUnitsInfoDic[label_Guid.Text].Materials[listBox_Props.SelectedIndex].Rate = Convert.ToDouble(textBox_rate.Text);
            }
            else
            {
                return;
            }
        }

        private void button_propattributequit_Click(object sender, EventArgs e)
        {
            textBox_molemass.Text = string.Empty;
            textBox_rate.Text = string.Empty;
        }
        #endregion
        #region 流程模拟模块
        private void listBox_Units_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(listBox_Units.SelectedItem == null)
            {
                return;
            }
            label_Guid.Text = ThermoPackageManager.Instance.NameToGuid[listBox_Units.SelectedItem.ToString()];
            //添加前溯模块
            //首先清空前溯模块
            comboBox_form.Items.Clear();
            for (int i = 0;i< ThermoPackageManager.Instance.FinalUnitsInfoDic[label_Guid.Text].unitguidform.Count;i++)
            {
                comboBox_form.Items.Add(ThermoPackageManager.Instance.FinalUnitsInfoDic[ThermoPackageManager.Instance.FinalUnitsInfoDic[label_Guid.Text].unitguidform[i].guid].Text);
            }
            if (ThermoPackageManager.Instance.FinalUnitsInfoDic[label_Guid.Text].unitguidform.Count != 0 && comboBox_later.Items.Count != 0)
            {
                comboBox_form.SelectedIndex = 0;
            }
            else
            {
                comboBox_form.Text = null;
            }
            //添加后缀模块
            //首先清空后缀模块
            comboBox_later.Items.Clear();
            for (int i = 0; i < ThermoPackageManager.Instance.FinalUnitsInfoDic[label_Guid.Text].unitguidto.Count; i++)
            {
                comboBox_later.Items.Add(ThermoPackageManager.Instance.FinalUnitsInfoDic[ThermoPackageManager.Instance.FinalUnitsInfoDic[label_Guid.Text].unitguidto[i].guid].Text);
            }
            if (ThermoPackageManager.Instance.FinalUnitsInfoDic[label_Guid.Text].unitguidto.Count != 0 && comboBox_later.Items.Count!=0)
            {
                comboBox_later.SelectedIndex = 0;
            }
            else
            {
                comboBox_later.Text= null;
            }
            //根据所选的模块将模块中的物质加入物质框中
            //使用权限设置
            SetPermissions(label_Guid.Text);
            groupBox_PropAttribute.Enabled = false;
            //刷新模块选择
            UnitsBindingChangeableContext();
        }
        private void SetPermissions(string Guid)
        {
            //物质设置框
            groupBox_materiaattribute.Enabled = false;
            //物质属性框
            groupBox_PropAttribute.Enabled = false;
            //通用设置框
            groupBox_normalsetting.Enabled = false;
            //流股,可以提供通用设置框，物质属性设置框的使用权限
            switch (tempUnitsInfoDic[label_Guid.Text].Shapename)
            {
                case "Stream":
                    groupBox_PropAttribute.Enabled = true;
                    groupBox_materiaattribute.Enabled = true;
                    groupBox_PropAttribute.Enabled = true;
                    groupBox_normalsetting.Enabled = true;
                    break;
                case "SimpleRectangle":
                    groupBox_materiaattribute.Enabled = true;
                    groupBox_PropAttribute.Enabled = true;
                    groupBox_normalsetting.Enabled = true;
                    break;
                case "ReactionTower":
                    //DSTWU简捷计算塔的操作界面
                    //DSTWUattribute dSTWUattribute = new DSTWUattribute();
                    //dSTWUattribute.Show();
                    break;
                case "Rapezoid":
                    //压缩机的操作界面
                    Compressorattribute  compressor = new Compressorattribute(Guid);
                    compressor.Show();
                    break;
                case "OvalShape":
                    //CSTR的操作界面
                    CSTRattribute cstr = new CSTRattribute(Guid);
                    cstr.Show();
                    break;
                default:
                    groupBox_PropAttribute.Enabled = false;
                    break;
            }
            
        }
        #endregion
        #region 通用设置
        //清除通用设置的信息
        private void btn_setquit_Click(object sender, EventArgs e)
        {
            textBox_tempature.Clear();
            textBox_pressure.Clear();
        }

        //将通过设置的信息添加进单元模块中
        private void btn_setOK_Click(object sender, EventArgs e)
        {
                DialogResult result =
                MessageBox.Show("确定模块通用设置吗？", "确认设置", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                //将过渡字典赋值给模块的模块字典
                tempUnitsInfoDic[label_Guid.Text].pressure = Convert.ToDouble(textBox_pressure.Text);
                tempUnitsInfoDic[label_Guid.Text].tempature = Convert.ToDouble(textBox_tempature.Text);
                }
                else
                {
                    return;
                }        
        }
        #endregion
        #region 模块选择刷新
        /// 刷新模块信息
        private void UnitsBindingChangeableContext()
        {
            UnitsAttributeBindingChangeableContext();
            UnitsPropsBindingChangeableContext();
            UnitsReactionBindingChangeableContext();
        }
        //刷新模块属性
        private void UnitsAttributeBindingChangeableContext()
        {
            textBox_tempature.Text = tempUnitsInfoDic[label_Guid.Text.ToString()].tempature.ToString();
            textBox_pressure.Text = tempUnitsInfoDic[label_Guid.Text.ToString()].pressure.ToString();
        }
        //刷新模块物质
        private void UnitsPropsBindingChangeableContext()
        {
            listBox_Props.Items.Clear();
            if(tempUnitsInfoDic[label_Guid.Text.ToString()].Materials == null)
            {
                return;
            }
            for (int i = 0; i < tempUnitsInfoDic[label_Guid.Text.ToString()].Materials.Count; i++)
            {
                listBox_Props.Items.Add(tempUnitsInfoDic[label_Guid.Text.ToString()].Materials[i].Name);
            }
        }
        //刷新模块反应
        private void UnitsReactionBindingChangeableContext()
        {
            if (tempUnitsInfoDic[label_Guid.Text.ToString()].reactionInfos == null)
            {
                return;
            }
            for (int i = 0; i < tempUnitsInfoDic[label_Guid.Text.ToString()].reactionInfos.Count; i++)
            {
            }
        }

        #endregion
        #region 反应选择刷新
        //刷新反应物数据
        private void ReactionBindingChangeableContext()
        {
        }
        //刷新反应物属性
        private void ReactionPropsBindingChangeableContext()
        {
        }
        //刷新反应产物属性
        private void ReactionProductPropsBindingChangeableContext()
        {
        }
        #endregion
        #region 物质选择刷新
        private void PropAttributeBindingChangeableContext()
        {
            if (listBox_Props.SelectedItem != null && listBox_Units.SelectedItem != null)
            {
                //刷新物质的摩尔数
                textBox_molemass.Text = tempUnitsInfoDic[label_Guid.Text.ToString()].Materials[listBox_Props.SelectedIndex].Mole.ToString();
                //刷新物质的摩尔单位
                //刷新物质的流速
                textBox_rate.Text = tempUnitsInfoDic[label_Guid.Text.ToString()].Materials[listBox_Props.SelectedIndex].Rate.ToString();
                //刷新物质的流速单位
            }
        }
        #endregion
        #region 取消确认按钮
        private void btn_quit_Click(object sender, EventArgs e)
        {
            DialogResult result =
            MessageBox.Show("确定取消修改吗？", "取消修改", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                //将信号的信息字典赋值给过渡字典
                tempUnitsInfoDic = new Dictionary<string, UnitsInfo>(ThermoPackageManager.Instance.FinalUnitsInfoDic);
            }
            else
            {
                return;
            }
        }

        private void button_Right_Click(object sender, EventArgs e)
        {
            if(textBox_tempature.Text == "0"|| textBox_pressure.Text == "0")
            {
                MessageBox.Show("温度或压力不能为零！");
                return;
            }
            //将当前选择的模块下的临时存储的反应字典存入后台字典中
            DialogResult result =
            MessageBox.Show("确定模块设置吗？", "确认设置", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                //将过渡字典赋值给模块的最终模块字典
                ThermoPackageManager.Instance.FinalUnitsInfoDic = new Dictionary<string, UnitsInfo>(tempUnitsInfoDic);
            }
            else
            {
                return;
            }
        }


        #endregion
        //物质选择
        private void listBox_Props_SelectedIndexChanged(object sender, EventArgs e)
        {
            PropAttributeBindingChangeableContext();
            if (listBox_Props.SelectedIndex!= -1&& ThermoPackageManager.Instance.FinalUnitsInfoDic[label_Guid.Text].Shapename == "Stream")
            {
                groupBox_PropAttribute.Enabled = true;
            }
        }
        private void button_Userdefined_Click(object sender, EventArgs e)
        {
            if(ThermoPackageManager.Instance.FinalUnitsInfoDic[label_Guid.Text].Shapename == "Diamond")
            {
                //用户自定义框
                LuaModule luaDefinedModule = new LuaModule(label_Guid.Text);
                luaDefinedModule.Show();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 弹出文件选择对话框让用户选择文件
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "JSON files (*.json)|*.json";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // 获取文件路径
                    string fileFullPath = openFileDialog.FileName;
                    //调用方法
                    FileManager.Instance.readfromfile(fileFullPath);
                    //内部数据覆盖
                }
                MessageBox.Show("打开成功");
                //刷新数据
                tempUnitsInfoDic = new Dictionary<string, UnitsInfo>(ThermoPackageManager.Instance.FinalUnitsInfoDic);
                UnitsBindingChangeableContext();
            }
            catch
            {
                MessageBox.Show("打开失败，检查文件");
            }
        }
    }
}
