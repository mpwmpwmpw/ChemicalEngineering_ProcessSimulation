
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
	[ToolShape(DisPlayText = "反应器")]
	public class Reactor : ShapeBase
	{
		#region Proterties

		private int _cornerRadius = 10;

		[Browsable(false), Description("圆角率"), Category("Layout")]
		public int CornerRadius
		{
			get
			{
				return _cornerRadius;
			}
			set
			{
				_cornerRadius = value;
			}
		}

		//private int _cornerRadius = 10;

		//[Browsable(true), Description("圆角率"), Category("Layout")]
		//public int CornerRadius
		//{
		//	get
		//	{
		//		return _cornerRadius;
		//	}
		//	set
		//	{
		//		_cornerRadius = value;
		//	}
		//}

		[Browsable(false)]
		public override string ShapeName => "Reactor";

		#endregion

		#region Constructor

		public Reactor() : base()
		{
			rectangle.Width = 100;
			rectangle.Height = 33;
		}

		/// <summary>
		/// Default ctor
		/// </summary>
		/// <param name="s"></param>
		public Reactor(DiagramControl s) : base(s)
		{
		}
		#endregion

		#region Methods

		/// <summary> 
		/// Paints the shape on the canvas
		/// </summary>
		/// <param name="g"></param> 
		public override void Paint(System.Drawing.Graphics g)
		{
			g.SmoothingMode = SmoothingMode.AntiAlias;
			Point point = new Point(0, 0);
			if (this.site != null)
				point = this.site.ViewOriginPoint.GetPoint();

			Brush brush = new SolidBrush(Color.White);
			Rectangle rect = new Rectangle(rectangle.X + point.X, rectangle.Y + point.Y, this.Width, this.Height);
			using (GraphicsPath graphicsPath = CreateRoundedRectanglePath(rect, (int)(_cornerRadius * Scale)))
			{
				g.FillPath(brush, graphicsPath);

				if (hovered || isSelected)
				{
					Pen p = new Pen(Color.GreenYellow, 2F);
					p.StartCap = LineCap.Round;
					p.EndCap = LineCap.Round;
					p.LineJoin = LineJoin.Round;
					g.DrawPath(p, graphicsPath);
				}
				else if (true)
				{
					Pen p = new Pen(Color.Black);
					p.StartCap = LineCap.Round;
					p.EndCap = LineCap.Round;
					p.LineJoin = LineJoin.Round;
					g.DrawPath(p, graphicsPath);
				}
			}

			base.Paint(g);
		}

		private GraphicsPath CreateRoundedRectanglePath(Rectangle rect, int cornerRadius)
		{
			GraphicsPath roundedRect = new GraphicsPath();
			roundedRect.AddArc(rect.X, rect.Y, cornerRadius * 2, cornerRadius * 2, 180, 90);
			roundedRect.AddLine(rect.X + cornerRadius, rect.Y, rect.Right - cornerRadius * 2, rect.Y);
			roundedRect.AddArc(rect.X + rect.Width - cornerRadius * 2, rect.Y, cornerRadius * 2, cornerRadius * 2, 270, 90);
			roundedRect.AddLine(rect.Right, rect.Y + cornerRadius * 2, rect.Right, rect.Y + rect.Height - cornerRadius * 2);
			roundedRect.AddArc(rect.X + rect.Width - cornerRadius * 2, rect.Y + rect.Height - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 0, 90);
			roundedRect.AddLine(rect.Right - cornerRadius * 2, rect.Bottom, rect.X + cornerRadius * 2, rect.Bottom);
			roundedRect.AddArc(rect.X, rect.Bottom - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 90, 90);
			roundedRect.AddLine(rect.X, rect.Bottom - cornerRadius * 2, rect.X, rect.Y + cornerRadius * 2);
			roundedRect.CloseFigure();
			return roundedRect;
		}
		#endregion
	}
}
