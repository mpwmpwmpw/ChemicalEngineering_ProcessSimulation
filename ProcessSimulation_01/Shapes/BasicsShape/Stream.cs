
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
	[ToolShape(DisPlayText = "流股")]
	public class Stream : ShapeBase
	{
		#region Proterties

		private int _offset = 20;

		[Browsable(false), Description("偏移"), Category("Layout")]
		public int Offset
		{
			get
			{
				return _offset;
			}
			set
			{
				_offset = value;
			}
		}


		[Browsable(false)]
		public override string ShapeName => "Stream";
		#endregion

		#region Constructor

		public Stream() : base()
		{
			rectangle.Width = 100;
			rectangle.Height = 13;
		}

		/// <summary>
		/// Default ctor
		/// </summary>
		/// <param name="s"></param>
		public Stream(DiagramControl s) : base(s)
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
			List<PointF> points = new List<PointF>();
			points.Add(new PointF(rectangle.X + point.X + (int)(_offset * Scale), rectangle.Y + point.Y + this.Height / 2));
			points.Add(new PointF(rectangle.X + point.X, rectangle.Y + point.Y));
			points.Add(new PointF(rectangle.X + point.X + this.Width - (int)(_offset * Scale), rectangle.Y + point.Y));
			points.Add(new PointF(rectangle.X + point.X + this.Width, rectangle.Y + point.Y + this.Height / 2));
			points.Add(new PointF(rectangle.X + point.X + this.Width - (int)(_offset * Scale), rectangle.Y + point.Y + this.Height));
			points.Add(new PointF(rectangle.X + point.X, rectangle.Y + point.Y + this.Height));
			using (GraphicsPath graphicsPath = CreateRoundedRectanglePath(points))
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

		private GraphicsPath CreateRoundedRectanglePath(List<PointF> points)
		{
			GraphicsPath roundedRect = new GraphicsPath();
			for (int i = 0; i < points.Count - 1; i++)
			{
				roundedRect.AddLine(points[i], points[i + 1]);
			}

			roundedRect.AddLine(points[points.Count - 1], points[0]);
			roundedRect.CloseFigure();
			return roundedRect;
		}
		#endregion
	}
}
