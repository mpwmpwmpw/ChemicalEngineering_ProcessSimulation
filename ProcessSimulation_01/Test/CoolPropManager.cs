using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;
using System.Threading.Tasks;
using SharpProp;
using SharpFluids;
using UnitsNet.NumberExtensions.NumberToPressure;
using UnitsNet.NumberExtensions.NumberToRatio;
using UnitsNet.NumberExtensions.NumberToTemperature;
using UnitsNet;

namespace DiagramDemo.BLL
{
    public class CoolPropManager : SingleInstance<CoolPropManager>
    {
        private CoolPropManager()
        { }
        #region 物性计算方法
        public double Cp(double P1,double T1,int index)
        {
            FluidsList num = new FluidsList();
            num = (FluidsList)Enum.GetValues(typeof(FluidsList)).GetValue(index);
            double ca = new SharpProp.Fluid(num).WithState(Input.Pressure((P1).Pascals()), Input.Temperature((T1).Kelvins())).SpecificHeat.JoulesPerKilogramKelvin;
            return ca;      
        }
        //利用CoolProp获取物性
        public string Calculate(string attribute = null, string attribute1 = null, double attributenum1 = 0, string attribute2 = null, double attributenum2 = 0, string prop = null, Mixture mixture = null)
        {
            //摩尔比焓HMOLAR
            //摩尔比熵SMOLAR
            //返回摩尔密度DMOLAR
            //质量比焓HMASS
            //质量比熵SMASS
            //质量密度
            //摩尔蒸汽分数计算
            if (prop == null)
            {
                switch (attribute)
                {
                    case "Phase":
                        //返回混合物的相位
                        return mixture.Phase.ToString();
                        break;
                    case "Q":
                        //返回混合物的摩尔蒸汽质量
                        return mixture.Quality.ToString();
                        break;
                    case "HMOLAR":
                        //返回混合物的摩尔焓
                        return mixture.Enthalpy.WattDaysPerKilogram.ToString();
                        break;
                    case "SMOLAR":
                        //返回混合物的摩尔熵
                        return mixture.Entropy.Value.ToString();
                        break;
                    case "DMOLAR":
                        //返回混合物的摩尔密度
                        return mixture.Density.KilogramsPerCubicMeter.ToString();
                        break;
                    case "HMASS":
                        //返回混合物的质量焓
                        return mixture.Enthalpy.WattDaysPerKilogram.ToString();
                        break;
                    case "SMASS":
                        //返回混合物的质量熵
                        return mixture.Entropy.Value.ToString();
                        break;
                    case "D":
                        //返回混合物的质量密度
                        return mixture.Density.KilogramsPerCubicMeter.ToString();
                        break;
                    default:
                        return "0";
                        break;

                }
            }
            string a = CoolProp.PropsSI(attribute, attribute1, attributenum1, attribute2, attributenum2, prop).ToString();
            return a;
        }

        //设置定温定压下的混合物物性集合
        public Mixture returnmixture(List<FluidsList> mixlist, List<UnitsNet.Ratio> mixratio, double pressure, double temperature)
        {
            var mixture = new Mixture(mixlist, mixratio).WithState(Input.Pressure(pressure.Pascals()), Input.Temperature(temperature.Kelvins()));
            return mixture;
        }
        //设置定温定压下的气液质量比例不同时的混合物物性集合
        public Mixture mixture(List<FluidsList> mixlist, List<UnitsNet.Ratio> mixratio, double pressure, double percent)
        {
            var mixture = new Mixture(mixlist, mixratio).WithState(Input.Pressure(pressure.Pascals()), Input.Quality(percent.Percent()));
            //输出温度
            return mixture;
        }
        #region 纯净物露点处性质
        //求气相物质在当前温度下露点的压力
        public double PropDewPre(FluidList fluid, double temp)
        {
            //饱和状态下
            var waterVapour = new SharpProp.Fluid((FluidsList)fluid).DewPointAt(temp.Kelvins());
            //求出水蒸气在500开尔文下的饱和蒸汽压
            return waterVapour.Pressure.Pascals;
        }
        //求出气相物质在当前压力下露点的温度
        public double PropDewTemp(FluidList fluid, double pre)
        {
            var waterVapour = new SharpProp.Fluid((FluidsList)fluid).DewPointAt(pre.Pascals());
            //.DewPointAt((pre).Pascals());
            //求出流体的泡点温度
            return waterVapour.Temperature.Value;
        }
        #endregion
        #region 纯净物泡点物性
        //求出液相物质在当前温度下的泡点的压力
        public double PropBubblePre(FluidList fluid, double temp)
        {
            var waterVapour = new SharpProp.Fluid((FluidsList)fluid).BubblePointAt(temp.Kelvins());
            return waterVapour.Pressure.Pascals;
        }
        //求出液相物质在当前压力下的泡点温度
        public double PropBubbleTemp(FluidList fluid, double pre)
        {
            var waterVapour = new SharpProp.Fluid((FluidsList)fluid).BubblePointAt(pre.Pascals());
            return waterVapour.Temperature.Value;
        }

        #endregion
        #region 纯净物两相点物性
        //求出液相物质的泡点温度
        public double PropTwoPhaseTemp(FluidList fluid, double pre, double ratio)
        {
            var waterVapour = new SharpProp.Fluid(FluidsList.Water).TwoPhasePointAt(pre.Pascals(), ratio.Percent());
            return waterVapour.Temperature.Value;
        }
        #endregion
        #endregion
    }
}
