using BasicsShape;
using System;
using System.Windows.Forms;
using DiagramDemo.BLL;
using DiagramDemoModel;

namespace DiagramDemo
{
    public partial class ProcessSimulate : Form
    {
        public ProcessSimulate()
        {
            InitializeComponent();
        }
        //图表控件中的点击的值变换时触发的事件
        private void diagramControl1_OnSelectElementChanged(object sender, FastAutomationFrame.Diagram.SelectElementChangedEventArgs e)
        {
            //属性网格的选择对象改变
            this.propertyGrid1.SelectedObject = sender;
        }
        //数据加载事件
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            #region Creation of a sample diagram

            #region The shapes
            //实体控件
            ReactionTower ent = new ReactionTower();
            this.diagramControl1.AddShape(ent);
            ent.X = 82;
            ent.Y = 80;
            ent.Text = "Entity";
            ent.Height = 33;
           // ent.BackGroundColor = Color.SteelBlue;
            //连接控件
            ReactionTower conn = new ReactionTower();
            this.diagramControl1.AddShape(conn);
            conn.X = -73;
            conn.Y = 219;
            conn.Text = "Connection";
            conn.Height = 33;
          //  conn.BackGroundColor = Color.LightSteelBlue;
            //基础形状控件
            ReactionTower shbase = new ReactionTower();
            this.diagramControl1.AddShape(shbase);
            shbase.X = 82;
            shbase.Y = 219;
            shbase.Text = "ShapeBase";
            shbase.Height = 33;
           // shbase.BackGroundColor = Color.LightSteelBlue;
            //连接器控件
            ReactionTower con = new ReactionTower();
            this.diagramControl1.AddShape(con);
            con.X = 247;
            con.Y = 219;
            con.Text = "Connector";
            con.Height = 33;
          //  con.BackGroundColor = Color.LightSteelBlue;
            //椭圆控件
            OvalShape oval = new OvalShape();
            this.diagramControl1.AddShape(oval);
            oval.X = -89;
            oval.Y = 376;
            oval.Text = "Oval";
            oval.Height = 33;
         //   oval.BackGroundColor = Color.AliceBlue;
            //矩形控件
            OvalShape rec = new OvalShape();
            this.diagramControl1.AddShape(rec);
            rec.X = 32;
            rec.Y = 376;
            rec.Text = "SimpleRectangle";
            rec.Height = 33; 
            rec.Width = 150;
        //    rec.BackGroundColor = Color.AliceBlue;
            //文本框控件
            OvalShape tl = new OvalShape();
            this.diagramControl1.AddShape(tl);
            tl.X = 207;
            tl.Y = 376;
            tl.Text = "TextLabel";
            tl.Height = 33;
        //    tl.BackGroundColor = Color.AliceBlue;

            #endregion

            #region The connections

            this.diagramControl1.AddConnection(ent.Connectors[0], conn.Connectors[3]);
            this.diagramControl1.AddConnection(ent.Connectors[0], con.Connectors[3]);
            this.diagramControl1.AddConnection(ent.Connectors[0], shbase.Connectors[3]);
            this.diagramControl1.AddConnection(shbase.Connectors[0], oval.Connectors[3]);
            this.diagramControl1.AddConnection(shbase.Connectors[0], rec.Connectors[3]);
            this.diagramControl1.AddConnection(shbase.Connectors[0], tl.Connectors[3]);

            #endregion

            #endregion
        }
        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "流程文件（*.dg）|*.dg";
            sfd.FilterIndex = 1;
            sfd.RestoreDirectory = true;
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                this.diagramControl1.Save(sfd.FileName);
            }
        }
        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            //在导入流程图之前，将模块数据记录清除
            ThermoPackageManager.Instance.FinalUnitsInfoDic.Clear();
            ThermoPackageManager.Instance.NameToGuid.Clear();

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "流程文件（*.dg）|*.dg";
            openFileDialog.FilterIndex = 1;
            openFileDialog.RestoreDirectory = true;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string msg= "打开成功";
                if (this.diagramControl1.Import(openFileDialog.FileName, out msg))
                {
                    MessageBox.Show("导入成功");
                }
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {}
        //流程搭建完成
        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            try
            {
                //清空所有数据
                ThermoPackageManager.Instance.FinalUnitsInfoDic.Clear();
                ThermoPackageManager.Instance.NameToGuid.Clear();



                //统计流程中模块的数量
                int ShapeCount = this.diagramControl1.shapes.Count;
                //统计流程中连接线的数量
                int ConsCount = this.diagramControl1.connections.Count;
                //第一步找出所有的流股输入口，并统计他们的物质数据
                //判断是否每个模块都有自己的标识名
                for (int i = 0; i < ShapeCount; i++)
                {
                    if (this.diagramControl1.shapes[i].Text == string.Empty)
                    {
                        MessageBox.Show("请确保每个模块都有自己的标识名！");
                        return;
                    }
                }
                //在模块拥有标识名的情况下将数据添加进BLL层中
                for (int i = 0; i < ShapeCount; i++)
                {
                    ThermoPackageManager.Instance.NameToGuid.Add(this.diagramControl1.shapes[i].Text, this.diagramControl1.shapes[i].ObjectID);
                    UnitsInfo aa = new UnitsInfo(this.diagramControl1.shapes[i].Text, this.diagramControl1.shapes[i].ShapeName);
                    ThermoPackageManager.Instance.FinalUnitsInfoDic.Add(this.diagramControl1.shapes[i].ObjectID, aa);
                }
                for (int j = 0; j < ConsCount; j++)
                {
                    ConnectorModel aa = new ConnectorModel((int)this.diagramControl1.connections[j].To.ConnectorDirection, this.diagramControl1.connections[j].To.ContainEntity.ObjectID);
                    ThermoPackageManager.Instance.FinalUnitsInfoDic[this.diagramControl1.connections[j].From.ContainEntity.ObjectID].unitguidto.Add(aa);
                    aa = new ConnectorModel((int)this.diagramControl1.connections[j].From.ConnectorDirection, this.diagramControl1.connections[j].From.ContainEntity.ObjectID);
                    ThermoPackageManager.Instance.FinalUnitsInfoDic[this.diagramControl1.connections[j].To.ContainEntity.ObjectID].unitguidform.Add(aa);
                }
                //需要检查反应模块的搭建是否存在问题
                if (ShapeCount == 0)
                {
                    MessageBox.Show("流程搭建有误！");
                }
                //打开流股设置窗口
                SimulateAttribute form = new SimulateAttribute();
                form.ShowDialog();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Simulate_FormClosed(object sender, FormClosedEventArgs e)
        {
            //将当前设置的模块下的临时存储的反应字典存入后台字典中
            DialogResult result =
            MessageBox.Show("需要保存该模拟流程吗？", "确认设置", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                //导出文件，保存文件
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "流程文件（*.dg）|*.dg";
                sfd.FilterIndex = 1;
                sfd.RestoreDirectory = true;
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    this.diagramControl1.Save(sfd.FileName);
                }
            }
            else
            {
                return;
            }
        }
    }
}
