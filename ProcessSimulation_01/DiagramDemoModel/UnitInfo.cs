using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramDemoModel
{
    public class UnitsInfo
    {
        //在UnitsInfo实例化时，根据shapename进行不同分类，分配不同的模块参数
        public UnitsInfo(string text,string shapename)
        {
            this.Text = text;
            this.Shapename = shapename;
            this.unitguidto = new List<ConnectorModel>();
            this.unitguidform = new List<ConnectorModel>(); 
            this.Materials = new List<MaterialsPackage>();
            if(shapename == "ReactionTower")
            {
                this.dSTWU = new DSTWUModel();
            }
            if (shapename == "Rapezoid")
            {
                this.Compressor = new CompressorModel();
            }
            if (shapename == "OvalShape")
            {
                this.CSTR = new CSTRModel();
            }
            if (shapename == "Diamond")
            {
                this.Extend = new ExtendModule();
            }
            else
            {
                this.reactionInfos = new List<ReactionInfo>();
                this.tempature = 0;
                this.pressure = 0;
                this.reactionInfos = new List<ReactionInfo>();
            }
        }
        //设备标识符（用户定义）
        public  string Text { get; set; } = string.Empty;
        //设备图元名称（开发者定义）
        public string Shapename { get; set; } = string.Empty;
        //后续设备的guid值集合
        public List<ConnectorModel> unitguidform { get; set; } = new List<ConnectorModel>();
        //前缀设备的guid值集合
        public List<ConnectorModel> unitguidto { get; set; } = new List<ConnectorModel>();
        //物质管理器
        public List<MaterialsPackage> Materials { get; set; } = new List<MaterialsPackage>();
        //反应信息
        public List<ReactionInfo> reactionInfos { get; set; } = new List<ReactionInfo>();
        //通用压力 
        public Double pressure { get; set; } = new Double();
        //通用温度
        public Double tempature { get; set; } = new Double();

        //DSTWU 简捷计算精馏塔
        public DSTWUModel dSTWU { get; set; } = null;
        //Compressor 压缩机
        public CompressorModel Compressor { get; set; } = null;
        //CSTR
        public CSTRModel CSTR { get; set; } = null;
        //扩展模块
        public ExtendModule Extend { get; set; } = null;
    }
}
