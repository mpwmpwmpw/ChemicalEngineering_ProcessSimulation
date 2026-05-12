using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace FastAutomationFrame.Diagram
{
	//实体类的属性
	public abstract class Entity
	{
		#region Fields
		/// <summary>
		/// 指示当前实体是否被鼠标悬停
		/// </summary>
		protected internal bool hovered = false;
		/// <summary>
		/// 该实体所属的图表控件
		/// </summary>
		protected DiagramControl site;
		/// <summary>
		/// 指示是否选择实体
		/// </summary>
		protected bool isSelected = false;

		/// <summary>
		/// 图形文本的默认字体
		/// </summary>
		protected Font font = new Font("Verdana", 10F);

		/// <summary>
		/// 默认黑色笔
		/// </summary>
		protected Pen blackPen = new Pen(Brushes.Black, 1F);

		#endregion

		//性能
		#region Properties

		[Browsable(false)]
		public string ObjectID { get; set; } = Guid.NewGuid().ToString();

		/// <summary>
		/// 获取或设置是否选择实体
		/// </summary>
		[Browsable(false)]
		public bool IsSelected
		{
			get { return isSelected; }
			set { isSelected = value; }
		}
		/// <summary>
		/// 获取或设置实体的站点
		/// </summary>
		[Browsable(false)]
		[XmlIgnore]
		public DiagramControl Site
		{
			get
			{
				return site;
			}
			set
			{
				site = value;
				SiteChanged();
			}
		}

		#endregion

		#region Constructor
		/// <summary>
		/// Default ctor
		/// </summary>
		public Entity()
		{
		}

		/// <summary>
		/// 实体所在地的连接件
		/// </summary>
		/// <param name="site"></param>
		public Entity(DiagramControl site)
		{
			this.site = site;
		}


		#endregion

		#region Methods

		protected virtual void SiteChanged()
		{
		}

		/// <summary>
		/// 在控件上绘制实体
		/// </summary>
		/// <param name="g">要在其上绘制的图形对象</param>
		public abstract void Paint(Graphics g);
		/// <summary>
		///测试形状是否被鼠标击中
		/// </summary>
		/// <param name="p"></param>
		/// <returns></returns>
		public abstract bool Hit(Point p);
		/// <summary>
		/// 使实体无效
		/// </summary>
		public abstract void Invalidate();
		/// <summary>
		/// 在画布上移动实体
		/// </summary>
		/// <param name="p">移动向量，不是绝对位置！</param>
		public abstract void Move(Point p);

		#endregion
	}
}
