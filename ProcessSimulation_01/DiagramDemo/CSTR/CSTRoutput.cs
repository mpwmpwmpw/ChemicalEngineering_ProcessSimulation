using DiagramDemo.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using NPOI;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System.IO;

namespace DiagramDemo.CSTR
{
    public partial class CSTRoutput : Form
    {
        public CSTRoutput(string Guid)
        {
            InitializeComponent();
            this.guid = Guid;
        }

        string guid = string.Empty;
        private void CSTRoutput_Load(object sender, EventArgs e)
        {
            listBox_Units.Items.Add("反应物浓度");
            listBox_Units.Items.Add("反应器温度");
        }

        private void listBox_Units_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox_Units.SelectedItem == null)
            {
                return;
            }
            //显示他的输出结果 压缩机模块
            if (listBox_Units.SelectedIndex== 0)
            {
                Value.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Rmin[60].ToString();
            }
            if (listBox_Units.SelectedIndex == 1)
            {
                Value.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Nmin[60].ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //显示他的输出结果 压缩机模块
            if (listBox_Units.SelectedIndex == 0)
            {
                draw1(60,400,ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Rmin);
            }
            if (listBox_Units.SelectedIndex == 1)
            {

                draw2(60, 400, ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Nmin, ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Xmin);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //导出数据   二元精馏降阶非线性模型数据.xlsx
            if (listBox_Units.SelectedIndex == 0)
            {
                SaveExcel(ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Rmin, "CSTR物质浓度数据.xlsx");
                MessageBox.Show("导出成功！");
            }
            if (listBox_Units.SelectedIndex == 1)
            {
                SaveExcel(ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Nmin, "CSTR反应器温度数据.xlsx");
                MessageBox.Show("导出成功！");
            }


        }
        #region 导出数据
        public void SaveExcel(double[] Num,string name)
        {
            // 创建工作簿对象
            NPOI.SS.UserModel.IWorkbook workbook = new XSSFWorkbook();

            // 创建工作表对象
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            // 将数据写入 Excel 工作表
            for (int i = 0; i < 1; i++)
            {
                IRow row = worksheet.CreateRow(i);
                for (int j = 0; j < (Num.Length); j++)
                {
                    ICell cell = row.CreateCell(j);
                    cell.SetCellValue(Num[j]);
                }
            }
            // 保存工作簿到文件
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filePath = Path.Combine(desktopPath, name);
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(fs);
            }
        }
        #endregion
        #region 绘制CSTR模型数据变化图
        //画图输入变量
        //1：横坐标最小值 2：横坐标最大值 3: 纵坐标最小值 4：纵坐标最大值 5：数据集合
        public void draw1(int N, int M, double[]x)
        {
            chart1.Series.Clear();
            chart1.Titles.Clear();
            chart1.AntiAliasing = AntiAliasingStyles.All;
            // 设置图表标题
            chart1.Titles.Clear();
            chart1.Titles.Add("CSTR连续搅拌釜反应器模型");

            // 设置X轴和Y轴的标题
            chart1.ChartAreas[0].AxisX.Title = "t/(s)";
            chart1.ChartAreas[0].AxisX.LabelStyle.Font = new System.Drawing.Font("Arial", 10);
            chart1.ChartAreas[0].AxisX.TitleFont = new System.Drawing.Font("Arial", 12);
            chart1.ChartAreas[0].AxisY.Title = "C/(mol/L)";
            chart1.ChartAreas[0].AxisY.LabelStyle.Font = new System.Drawing.Font("Arial", 10);
            chart1.ChartAreas[0].AxisY.TitleFont = new System.Drawing.Font("Arial", 12);
            chart1.Legends[0].Font = new System.Drawing.Font("Arial", 10);

            // 设置X轴和Y轴的最小值和最大值
            chart1.ChartAreas[0].AxisX.Minimum = 0;
            chart1.ChartAreas[0].AxisX.Maximum = 60;
            chart1.ChartAreas[0].AxisY.Minimum = 0;
            chart1.ChartAreas[0].AxisY.Maximum = 6.5;
            drawseries1(N, M, x, Color.Black, "物料浓度");
        }
        //在图表中添加曲线
        public void drawseries1(int N, int M, double[] x, Color color, string name)
        {
            // 创建存储数据的List
            List<double> xData = new List<double> { }; // X轴数据
            List<double> yData = new List<double> { }; // Y轴数据
            xData.Add(0);
            yData.Add(x[0]);
            for (int i = 1; i <= N; i++)
            {
                xData.Add(i);
                yData.Add(x[i]);
            }
            // 创建Series对象
            System.Windows.Forms.DataVisualization.Charting.Series series = new System.Windows.Forms.DataVisualization.Charting.Series(name);
            series.ChartType = SeriesChartType.Line; // 指定曲线类型为线性图
                                                     //series.MarkerSize = 15;//new System.Drawing.Font("Arial",50);
            series.Color = color;

            // 添加数据点到Series对象中
            for (int i = 0; i < xData.Count; i++)
            {
                series.Points.AddXY(xData[i], yData[i]);
            }
            // 将Series对象添加到Chart控件中
            chart1.Series.Add(series);
        }
        public void draw2(int N, int M, double[]x,double[]y)
        {
            chart1.Series.Clear();
            chart1.Titles.Clear();
            chart1.AntiAliasing = AntiAliasingStyles.All;
            // 设置图表标题
            chart1.Titles.Add("CSTR连续搅拌釜反应器模型");

            // 设置X轴和Y轴的标题
            chart1.ChartAreas[0].AxisX.Title = "t/(s)";
            chart1.ChartAreas[0].AxisX.LabelStyle.Font = new System.Drawing.Font("Arial", 10);
            chart1.ChartAreas[0].AxisX.TitleFont = new System.Drawing.Font("Arial", 12);
            chart1.ChartAreas[0].AxisY.Title = "T/(K)";
            chart1.ChartAreas[0].AxisY.LabelStyle.Font = new System.Drawing.Font("Arial", 10);
            chart1.ChartAreas[0].AxisY.TitleFont = new System.Drawing.Font("Arial", 12);
            chart1.Legends[0].Font = new System.Drawing.Font("Arial", 10);

            // 设置X轴和Y轴的最小值和最大值
            chart1.ChartAreas[0].AxisX.Minimum = 0;
            chart1.ChartAreas[0].AxisX.Maximum = 60;
            chart1.ChartAreas[0].AxisY.Minimum = 298;
            chart1.ChartAreas[0].AxisY.Maximum = 301;
            Drawseries2(N, M, x, Color.Black, "反应温度");
            Drawseries2(N, M, y, Color.Red, "反应温度(控制)");
        }
        //在图表中添加曲线
        public void Drawseries2(int N, int M, double[] x, Color color, string name)
        {
            // 创建存储数据的List
            List<double> xData = new List<double> { }; // X轴数据
            List<double> yData = new List<double> { }; // Y轴数据
            xData.Add(0);
            yData.Add(x[0]);
            for (int i = 1; i <= N; i++)
            {
                xData.Add(i);
                yData.Add(x[i]);
            }
            // 创建Series对象
            System.Windows.Forms.DataVisualization.Charting.Series series = new System.Windows.Forms.DataVisualization.Charting.Series(name);
            series.ChartType = SeriesChartType.Line; // 指定曲线类型为线性图
                                                     //series.MarkerSize = 15;//new System.Drawing.Font("Arial",50);
            series.Color = color;

            // 添加数据点到Series对象中
            for (int i = 0; i < xData.Count; i++)
            {
                series.Points.AddXY(xData[i], yData[i]);
            }
            // 将Series对象添加到Chart控件中
            chart1.Series.Add(series);
        }
        #endregion 
    }
}
