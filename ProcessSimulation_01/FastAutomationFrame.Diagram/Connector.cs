
using FastAutomationFrame.Diagram.Collections;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastAutomationFrame.Diagram
{
	//事件参数
	//LocationEventArgs
	//位置事件参数
	public class LocationEventArgs : EventArgs
	{
		public int OffsetX = 0;
		public int OffsetY = 0;
	}
	//附件更改事件参数
	public class AttachedToChangedEventArgs : EventArgs
	{
		public Connector New { get; set; }
	}

	/// <summary>
	/// 连接点.
	/// </summary>
	public class Connector : Entity
	{

		#region Events

		public event EventHandler<LocationEventArgs> LocationChanged;
		private void OnLocationChanged(LocationEventArgs e)
		{
			LocationChanged?.Invoke(this, e);
		}
		public event EventHandler<AttachedToChangedEventArgs> AttachedToChanged;
		private void OnAttachedToChanged(AttachedToChangedEventArgs e)
		{
			AttachedToChanged?.Invoke(this, e);
		}

		#endregion

		#region Fields
		/// <summary>
		/// 此连接器的位置
		/// </summary>
		protected DiagramPoint point;
		/// <summary>
		/// 连接到此连接器的连接器
		/// </summary>
		protected ConnectorCollection attachedConnectors;
		/// <summary>
		///连接此连接器的连接器数组（如果有）
		/// </summary>
		protected Connector attachedTo;
		/// <summary>
		///此连接器的名称
		/// </summary>
		protected string name;
		#endregion

		#region Properties

		public Entity ContainEntity { get; set; }

		public int ConnectorsIndexOfContainEntity { get; set; } = -1;

		/// <summary>
		/// The name of this connector
		/// </summary>
		public string Name
		{
			get { return name; }
			set { name = value; }
		}

		[Browsable(false)]
		public string OwnerID { get; set; }

		[Browsable(false)]
		public int Index { get; set; } = 0;

		private ConnectorDirection? _connectorDirection = null;
		public ConnectorDirection ConnectorDirection
		{
			get
			{
				if (_connectorDirection != null && point != null)
					point.ConnectorDirection = (ConnectorDirection)_connectorDirection;

				if (point == null)
					return _connectorDirection == null ? ConnectorDirection.None : (ConnectorDirection)_connectorDirection;

				return point.ConnectorDirection;
			}
			set
			{
				if (point != null)
					point.ConnectorDirection = value;
				_connectorDirection = value;
			}
		}

		/// <summary>
		/// If the connector is attached to another connector
		/// </summary>
		public Connector AttachedTo
		{
			get { return attachedTo; }
			set
			{
				attachedTo = value;
				point = attachedTo.point.Copy();
				_connectorDirection = attachedTo.ConnectorDirection;
				OnAttachedToChanged(new AttachedToChangedEventArgs() { New = value });
			}
		}

		/// <summary>
		/// The location of this connector
		/// </summary>
		public DiagramPoint Point
		{
			get { return point; }
			set { point = value; if (_connectorDirection != null) point.ConnectorDirection = (ConnectorDirection)_connectorDirection; }
		}

		#endregion

		#region Constructor
		/// <summary>
		/// Default connector
		/// </summary>
		public Connector()
		{
			attachedConnectors = new ConnectorCollection();
		}

		/// <summary>
		/// Constructs a connector, passing its location
		/// </summary>
		/// <param name="p"></param>
		public Connector(DiagramPoint p)
		{
			attachedConnectors = new ConnectorCollection();
			Point = p;
		}

		#endregion

		#region Methods
		/// <summary>
		///绘连接件
		/// </summary>
		/// <param name="g"> </param>
		public override void Paint(Graphics g)
		{
			if (hovered && this.site != null)
				g.FillRectangle(Brushes.Cyan, point.X + this.site.ViewOriginPoint.GetPoint().X - 5, point.Y + this.site.ViewOriginPoint.GetPoint().Y - 5, 10, 10);
			//else
			//	g.FillRectangle(Brushes.Green, point.X + this.site.ViewOriginPoint.X - 2, point.Y + this.site.ViewOriginPoint.Y - 2, 4, 4);
		}

		/// <summary>
		/// 测试鼠标是否点击连接件
		/// </summary>
		/// <param name="p"></param>
		/// <returns></returns>
		public override bool Hit(Point p)
		{
			p.X = p.X - this.site.ViewOriginPoint.GetPoint().X;
			p.Y = p.Y - this.site.ViewOriginPoint.GetPoint().Y;

			Point a = p;
			Point b = point.GetPoint();
			b.Offset(-7, -7);
			//a.Offset(-1,-1);
			Rectangle r = new Rectangle(a, new Size(0, 0));
			Rectangle d = new Rectangle(b, new Size(15, 15));
			return d.Contains(r);
		}

		/// <summary>
		/// 使连接器失效
		/// </summary>
		public override void Invalidate()
		{
			Point p = point.GetPoint();
			p.X += this.site.ViewOriginPoint.GetPoint().X;
			p.Y += this.site.ViewOriginPoint.GetPoint().Y;
			p.Offset(-5, -5);
			site.Invalidate(new Rectangle(p, new Size(10, 10)));
		}

		/// <summary>
		/// 使用给定的偏移向量移动连接器
		/// </summary>
		/// <param name="p"></param>
		public override void Move(Point p)
		{
			OnLocationChanged(new LocationEventArgs() { OffsetX = p.X, OffsetY = p.Y });
			this.point.X = this.point.X + p.X;
			this.point.Y = this.point.Y + p.Y;
			for (int k = 0; k < attachedConnectors.Count; k++)
				attachedConnectors[k].Move(p);
		}

		/// <summary>
		/// 将给定连接器连接到此连接器
		/// </summary>
		/// <param name="c"></param>
		public void AttachConnector(Connector c)
		{
			//将先前的删除的连接件（如果有）
			if (c.attachedTo != null)
			{
				c.attachedTo.attachedConnectors.Remove(c);
			}
			attachedConnectors.Add(c);
			c.AttachedTo = this;

		}

		/// <summary>
		///从该连接器上分离给定连接器
		/// </summary>
		/// <param name="c"></param>
		public void DetachConnector(Connector c)
		{
			attachedConnectors.Remove(c);
		}

		/// <summary>
		/// 从任何其他连接器上释放此连接器
		/// </summary>
		public void Release()
		{
			if (this.attachedTo != null)
			{
				this.attachedTo.attachedConnectors.Remove(this);
				this.AttachedTo = null;
			}

		}

		#endregion
	}
}
