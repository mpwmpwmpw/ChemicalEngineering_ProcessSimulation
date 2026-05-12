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

namespace DiagramDemo.Compressor
{
    public partial class Compressorattribute : Form
    {
        public Compressorattribute(string guid)
        {
            InitializeComponent();
            this.guid = guid;
        }
        //定义一个临时字典，Key值用于存储模块的Guid值，Value值用于存储反应器属性Model
        public Dictionary<string, UnitsInfo> tempUnitsInfoDic = new Dictionary<string, UnitsInfo>();
        public string guid { get; set; } = String.Empty;
        private void Compressorattribute_Load(object sender, EventArgs e)
        {
            pressure.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Compressor.stages.ToString();
            textBox_xishu.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Compressor.refluxratio.ToString();
            textBox_xiaolv.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Compressor.condenserpressure.ToString();
        }
        private void textBox_condenserpressure_TextChanged(object sender, EventArgs e)
        {
        }
        private void button_quit_Click(object sender, EventArgs e)
        {
        }
        private void button_right_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show("确定压缩机属性吗？", "确认设置", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                //针对压缩机模块，将模块数据存入最终字典
                //出口压力
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Compressor.stages = Convert.ToInt32(pressure.Text);
                //绝热系数
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Compressor.refluxratio = Convert.ToDouble(textBox_xishu.Text);
                //等熵效率
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Compressor.condenserpressure = Convert.ToDouble(textBox_xiaolv.Text);
            }
            else
            {
                return;
            }
        }
        private void textBox_refluxratio_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox_reboilerpressure_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
