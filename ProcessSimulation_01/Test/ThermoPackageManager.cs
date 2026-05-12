using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharpFluids;
using UnitsNet;
using Common;
using SharpProp;
using UnitsNet.Units;
using DiagramDemoModel;

namespace DiagramDemo.BLL
{   //模块数据包设置为泛型类
	public class ThermoPackageManager : SingleInstance<ThermoPackageManager>
	{
		private ThermoPackageManager()
		{ }
		//最终的模块字典
		public Dictionary<string, UnitsInfo> FinalUnitsInfoDic = new Dictionary<string, UnitsInfo>();
		public Dictionary<string, string> NameToGuid { get; set; } = new Dictionary<string, string>();

	}
}
