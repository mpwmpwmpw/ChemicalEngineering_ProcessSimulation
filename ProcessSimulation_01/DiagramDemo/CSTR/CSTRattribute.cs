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

namespace DiagramDemo.CSTR
{
    public partial class CSTRattribute : Form
    {
        public CSTRattribute(string guid)
        {
            InitializeComponent();
            this.guid = guid;
        }
        public string guid { get; set; } = String.Empty;

        private void button_right_Click(object sender, EventArgs e)
        {
            DialogResult result =
              MessageBox.Show("确定CSTR属性吗？", "确认设置", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                //针对压缩机模块，将模块数据存入最终字典
                //反应热
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.fanyingre= Convert.ToDouble(fanyingre.Text);
                //比热容
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.birerong = Convert.ToDouble(birerong.Text);
                //密度
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.midu = Convert.ToDouble(midu.Text);
                //指数因子
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.zhishuyinzi = Convert.ToDouble(zhishuyinzi.Text);
                //速率常数
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.sulvchangshu = Convert.ToDouble(sulvchangshu.Text);
                //热传递项
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.rechuandixiang = Convert.ToDouble(rechuandixiang.Text);
                //反应器容积
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.fanyingqirongji = Convert.ToDouble(fanyinqirongji.Text);
                //冷凝器温度
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.lenqueji = Convert.ToDouble(lenqueji.Text);
                if (checkBox1.Checked == false)
                {
                    //OPC通信
                    ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.OPC = false;
                }
                else {
                    //OPC通信
                    ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.OPC = true;
                    ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time = Convert.ToDouble(textBox7.Text);
                    ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.index = Convert.ToInt32(textBox1.Text);
                }
            }
            else
            {
                return;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        { }

        private void CSTRattribute_Load(object sender, EventArgs e)
        {
            //反应热
            fanyingre.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.fanyingre.ToString();
            //比热容
            birerong.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.birerong.ToString();
            //密度
            midu.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.midu.ToString();
            //指数因子
            zhishuyinzi.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.zhishuyinzi.ToString();
            //速率常数
            sulvchangshu.Text =  ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.sulvchangshu.ToString();
            //热传递项
            rechuandixiang.Text =  ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.rechuandixiang.ToString();
            //反应器容积
            fanyinqirongji.Text =  ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.fanyingqirongji.ToString();
            //冷凝器温度
            lenqueji.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.lenqueji.ToString();
            //OPC通信
            checkBox1.Checked = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.OPC;
            //间隔时间
            textBox7.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time.ToString();
            //OPC信号位号
            textBox1.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.index.ToString();
        }
    }
}
