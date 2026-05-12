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

namespace DiagramDemo.DSTWU
{
    public partial class DSTWUoutput : Form
    {
        public DSTWUoutput(string guid)
        {
            InitializeComponent();
            //最小回流比
            label_minimumrefluxratio.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Rmin.ToString();
            //实际回流比
            label_actualrefluxratio.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.refluxratio.ToString();
            //最小理论数
            label_minimunnumberofstages.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Nmin.ToString();
            //实际理论数
            label_numberofactualsatges.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.N.ToString();
            //进料位置
            label_feedstage.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Nin.ToString();

        }

        private void DSTWUoutput_Load(object sender, EventArgs e)
        {

        }
    }
}
