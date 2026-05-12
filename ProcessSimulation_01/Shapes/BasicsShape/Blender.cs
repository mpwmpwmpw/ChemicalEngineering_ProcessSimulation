using FastAutomationFrame.Diagram;
using FastAutomationFrame.Diagram.FAttribute;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicsShape
{
	[ToolShape(DisPlayText = "混合器")]
	public class Blender : ShapeBase
	{
		#region Proterties
		//是否允许浏览:否
		[Browsable(false)]
		public override string ShapeName => "Blender";

		#endregion

		#region Constructor

		public Blender() : base()
		{
			rectangle.Width = 50;
			rectangle.Height = 50;
		}

		/// <summary>
		///默认连接件
		/// </summary>
		/// <param name="s"></param>
		public Blender(DiagramControl s) : base(s)
		{
			rectangle.Width = 50;
			rectangle.Height = 50;
		}
		#endregion

		#region Methods

		/// <summary>
		/// 在画布上绘制形状
		/// </summary>
		/// <param name="g">图像</param>
		public override void Paint(System.Drawing.Graphics g)
		{
			g.SmoothingMode = SmoothingMode.AntiAlias;
			Point point = new Point(0, 0);
			//该实体被拖拽的位置不为空执行
			if (this.site != null)
				point = this.site.ViewOriginPoint.GetPoint();

			Brush brush = new SolidBrush(Color.White);
			//画圆形
			g.FillEllipse(brush,
					rectangle.X + point.X,
					rectangle.Y + point.Y,
					this.Width,
					this.Height);
			//被悬停或被选择
			if (hovered || isSelected)
			{
                //画笔颜色
				Pen p = new Pen(Color.GreenYellow, 2F);
				//圆的状态起点
				p.StartCap = LineCap.Round;
				//圆的状态起点
				p.EndCap = LineCap.Round;
				//圆的状态起点
				p.LineJoin = LineJoin.Round;
				g.DrawEllipse(p,
					rectangle.X + point.X,
					rectangle.Y + point.Y,
					this.Width,
					this.Height);
			}
			//显示边框
			else if (true)
			{
				Pen p = new Pen(Color.Black);
				p.StartCap = LineCap.Round;
				p.EndCap = LineCap.Round;
				p.LineJoin = LineJoin.Round;
				g.DrawEllipse(p,
					rectangle.X + point.X,
					rectangle.Y + point.Y,
					this.Width,
					this.Height);
			}

			base.Paint(g);
		}

		#endregion
	}
}
