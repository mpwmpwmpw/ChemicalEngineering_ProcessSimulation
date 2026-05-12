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

namespace DiagramDemo.Compressor
{
    public partial class Compressoroutput : Form
    {
        public Compressoroutput(string guid)
        {
            InitializeComponent();
            //输出温度
            outtemp.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Compressor.Rmin.ToString();
            //功耗
            gonghao.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Compressor.Nmin.ToString();
           
        }

        private void Compressoroutput_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
