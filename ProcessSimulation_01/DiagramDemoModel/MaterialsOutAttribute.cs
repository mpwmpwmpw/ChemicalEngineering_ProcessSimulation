using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramDemoModel
{
    public class MaterialsOutAttribute
    {
        //摩尔蒸汽分数
        public string MolarSteamFraction { get; set; }
        //摩尔液体分数
        public string MolarLiquidFraction { get; set; }
        //摩尔固体分数
        public string MolarSolidFraction { get; set; }
        //质量蒸汽分数
        public string MassSteamFraction { get; set; }
        //质量液体分数
        public string MassLiquidFraction { get; set; }
        //质量固体分数
        public string MassSolidFraction { get; set; }
        //摩尔焓
        public string MolarEnthalpy { get; set; }
        //摩尔熵
        public string MolarEntropy { get; set; }
        //摩尔密度
        public string MolarDensity { get; set; }
        //质量焓
        public string MassEnthalpy { get; set; }
        //质量熵
        public string MassEntropy { get; set; }
        //质量密度
        public string MassDensity { get; set; }
        //平均兆瓦
        public string AverageMW { get; set; }
        //摩尔流量
        public string MolarTraffic { get; set; }
        //摩尔分数
        public string MolarTraction { get; set; }
        //质量流量
        public string MassTraffic { get; set; }
        //质量分数
        public string MassTractio { get; set; }
        //体积流量
        public string VolumeTraffic { get; set; }

    }
}
