using DiagramDemo.DSTWU;
using DiagramDemo.BLL;
using DiagramDemoModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiagramDemo
{
    public partial class DSTWUattribute : Form
    {
        public DSTWUattribute(string guid)
        {
            InitializeComponent();
            this.guid = guid;
            //塔顶温度为结果组分的露点温度
            //塔底温度为结果组分的泡点温度
            //对精馏模块的前溯数据进行传输，DSTWU模块只能有一个入口
            ThermodynamicCalculateManager.Instance.UnitMaterialTransfor(guid);
            //轻重组分分类
            HKLK(guid);
            //定义一个临时字典，Key值用于存储模块的Guid值，Value值用于存储反应器属性Model
            tempunitsInfo = new UnitsInfo(String.Empty, guid);
         }
        public UnitsInfo tempunitsInfo { get; set; }
        public string guid { get; set; } = String.Empty;
        private void DSTWUattribute_Load(object sender, EventArgs e)
        {
            comboBox_comp1.SelectedIndex = 0;
            comboBox_comp2.SelectedIndex = 0;
            comboBox_condenserpressureunit.SelectedIndex = 0;
            comboBox_reboilerpressureunit.SelectedIndex = 0;
            tempunitsInfo = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid];
            //将输入流股中的物质放入轻重组分选择框中，举例：4种物质选择前三种物质放到轻组分中，一旦选中轻组分，则重组分确定为沸点略高于该物质的物质。
            foreach(MaterialsPackage material in ThermoPackageManager.Instance.FinalUnitsInfoDic[ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].unitguidform[0].guid].Materials)
            {
                //向轻组分物质框中添加物质
                comboBox_comp1.Items.Add(material.Name);
                //向重组分物质框中添加物质
                comboBox_comp2.Items.Add(material.Name);
            }
        }

        //DSTWU简捷计算沸点排序温度，由入口处温度划分轻组分和重组分
        private void HKLK(string guid)
        {
        }

        private void button_right_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show("确定DSTWU塔设置吗？", "确认设置", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                //针对塔模块，将模块数据存入最终字典
                //塔板数
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.stages = Convert.ToInt32(numericUpDown_stages.Value);
                //操作回流比
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.refluxratio = Convert.ToDouble(textBox_refluxratio.Text);
                //冷凝器压力（帕斯卡）
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.condenserpressure = Convert.ToDouble(textBox_condenserpressure.Text);
                //再沸器压力（帕斯卡）
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.reboilerpressure = Convert.ToDouble(textBox_reboilerpressure.Text);
                //进行DSTWU模块计算,将结果反馈到输出界面中
                ThermodynamicCalculateManager.Instance.DSTWUCalculate(guid);
            }
            else
            {
                return;
            }
        }

        private void button_compreflux_Click(object sender, EventArgs e)
        {
            DialogResult result =
                  MessageBox.Show("确定当前组分回收率设置吗？", "确认设置", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                //确定轻组分名称
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Lname = comboBox_comp1.SelectedItem.ToString();
                //确定轻组分回收率
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Lrecover = Convert.ToDouble(textBox_recov1.Text);
                //确定重组分名称
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Hname = comboBox_comp2.SelectedItem.ToString();
                //确定重组分回收率
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Hrecover = Convert.ToDouble(textBox_recov2.Text);
            }
            else
            {
                return;
            }
        }

        private void comboBox_comp1_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (MaterialsPackage material in ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Materials)
            {
                if (material.Name == comboBox_comp1.SelectedItem.ToString())
                {
                    textBox_recov1.Text = material.Recover.ToString();
                }
            }
        }

        private void comboBox_comp2_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (MaterialsPackage material in ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Materials)
            {
                if (material.Name == comboBox_comp2.SelectedItem.ToString())
                {
                    textBox_recov2.Text = material.Recover.ToString();
                }
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button_quit_Click(object sender, EventArgs e)
        {

        }
    }
}
