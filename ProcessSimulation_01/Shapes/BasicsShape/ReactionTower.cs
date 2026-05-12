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
	[ToolShape(DisPlayText = "精馏塔")]
	public class ReactionTower : ShapeBase
	{
		#region Proterties

		[Browsable(false)]
		public override string ShapeName => "ReactionTower";

		#endregion

		#region Constructor

		public ReactionTower() : base()
		{
			//形状长宽尺寸
			rectangle.Width = 100;
			rectangle.Height = 33;
		}

		/// <summary>
		/// 默认连接件
		/// </summary>
		/// <param name="s"></param>
		public ReactionTower(DiagramControl s) : base(s)
		{
		}
		#endregion

		#region Methods

		/// <summary>
		/// 在画布上画图
		/// </summary>
		/// <param name="g"></param>
		public override void Paint(System.Drawing.Graphics g)
		{
			g.SmoothingMode = SmoothingMode.AntiAlias;
			Point point = new Point(0, 0);

			if (this.site != null)
				point = this.site.ViewOriginPoint.GetPoint();

			Brush brush = new SolidBrush(Color.White);
			g.FillRectangle(brush,
					rectangle.X + point.X,
					rectangle.Y + point.Y,
					this.Width,
					this.Height);

			if (hovered || isSelected)
			{
				Pen p = new Pen(Color.GreenYellow, 2F);
				p.StartCap = LineCap.Round;
				p.EndCap = LineCap.Round;
				p.LineJoin = LineJoin.Round;
				//绘图
				g.DrawRectangle(p,
					rectangle.X + point.X,
					rectangle.Y + point.Y,
					this.Width,
					this.Height);
			}
			else if (true)
			{
				Pen p = new Pen(Color.Black);
				p.StartCap = LineCap.Round;
				p.EndCap = LineCap.Round;
				p.LineJoin = LineJoin.Round;
				//绘图（矩形）pen.DrawRectangle(实例对象，起始横坐标，起始纵坐标，矩形宽，矩形长)
				g.DrawRectangle(p,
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
