using DiagramDemo.Compressor;
using DiagramDemo.CSTR;
using DiagramDemo.BLL;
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
    public partial class RunOutPut : Form
    {
        public RunOutPut()
        {
            InitializeComponent();
        }

        private void listBox_Units_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox_Units.SelectedItem == null)
            {
                return;
            }
            label_Guid.Text = ThermoPackageManager.Instance.NameToGuid[listBox_Units.SelectedItem.ToString()];
            //显示他的输出结果 压缩机模块
            if (ThermoPackageManager.Instance.FinalUnitsInfoDic[label_Guid.Text].Shapename == "Rapezoid")
            {
                Compressoroutput compressoroutput = new Compressoroutput(label_Guid.Text);
                compressoroutput.Show();
            } 
            //显示他的输出结果  CSTR模型
            if (ThermoPackageManager.Instance.FinalUnitsInfoDic[label_Guid.Text].Shapename == "OvalShape")
            {
                //Compressoroutput compressoroutput = new Compressoroutput(label_Guid.Text);
                //compressoroutput.ShowDialog();
                CSTRoutput cstr = new CSTRoutput(label_Guid.Text);
                cstr.Show();
            }
        }

        private void RunOut_Load(object sender, EventArgs e)
        {
            foreach (string i in ThermoPackageManager.Instance.FinalUnitsInfoDic.Keys)
            {
                if(ThermoPackageManager.Instance.FinalUnitsInfoDic[i].Shapename!="Stream")
                {
                    listBox_Units.Items.Add(ThermoPackageManager.Instance.FinalUnitsInfoDic[i].Text);
                }
            }
        }
    }
}
