using System;
using System.Collections.Generic;
using Common;
using SharpProp;
using UnitsNet.NumberExtensions.NumberToPressure;
using UnitsNet.NumberExtensions.NumberToRatio;
using UnitsNet.NumberExtensions.NumberToTemperature;
using DiagramDemoModel;
using SharpFluids;
using MathNet.Numerics.OdeSolvers;
using DiagramDemo.BLL;
using MathNet.Symbolics;
using NLua;
using System.IO;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System.Linq;

namespace DiagramDemo.BLL
{
    public class ThermodynamicCalculateManager : SingleInstance<ThermodynamicCalculateManager>
    {
        private ThermodynamicCalculateManager()
        {
        }
        //记录出口模块数据的计算包
        public Dictionary<string, CalculateInfo> FinalOutUnitsInfoDic = new Dictionary<string, CalculateInfo>();
        #region 进行流程可行性分析计算
        public Boolean FeasibilityAnalysis()
        {
            //检查流程的完整性，模块物质传递之前是否有冲突和冗余
            int count = 0;
            //目前不支持循环计算
            foreach (string item in ThermoPackageManager.Instance.FinalUnitsInfoDic.Keys)
            {
                if (ThermoPackageManager.Instance.FinalUnitsInfoDic[item].unitguidto.Count != 0)
                {
                    count++;
                }
            }
            if (count == ThermoPackageManager.Instance.FinalUnitsInfoDic.Count)
            {
                return false;
            }
            return true;
        }
        #endregion
        #region 流程模拟模块数据反应计算
        public Boolean ReactionCalculate(string guid)
        {
            //如果模块反应数不为零，进行反应数据计算
            if (ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].reactionInfos.Count != 0)
            {
                //计算反应结果，遍历模块反应
                foreach (ReactionInfo item in ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].reactionInfos)
                {
                    foreach (MaterialsPackage materials in ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Materials)
                    {
                        if (item.ReactionPropslist[0].ReactionPropName == materials.Name)
                        {
                            //先将反应产物加入物质中
                            foreach (ReactionProductPropInfo product in item.ReactionProductPropslist)
                            {
                                MaterialsPackage tt = new MaterialsPackage();
                                tt.Name = product.ReactionProductPropName;
                                //产物的摩尔量等于产物反应中的反应常数比上反应物A的反应常数的差乘上反应物A的摩尔量
                                tt.Mole = (product.ReactionProductPropNum / item.ReactionPropslist[0].ReactionPropNum) * (materials.Mole * item.ReactionPropslist[0].ReactionPropRate);
                                tt.Rate = 0;
                                //增加新物质量
                                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Materials.Add(tt);
                            }
                        }
                    }
                }
                //计算反应结果，遍历模块反应
                foreach (ReactionInfo item in ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].reactionInfos)
                {
                    //当前反应物质总量需要减去反应物质量
                    foreach (ReactionPropInfo prop in item.ReactionPropslist)
                    {
                        foreach (MaterialsPackage materials in ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Materials)
                        {
                            if (prop.ReactionPropName == materials.Name)
                            {
                                MaterialsPackage ll = new MaterialsPackage();
                                ll.Name = materials.Name;
                                ll.Mole = materials.Mole * (1 - prop.ReactionPropRate);
                                ll.Rate = materials.Rate;
                                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Materials.Remove(materials);
                                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Materials.Add(ll);
                            }
                        }
                    }
                }
            }
            return true;
            //
        }
        #endregion

        #region 简捷精馏塔的运算
        public void DSTWUCalculate(string guid)
        {   //在连续精馏塔中分离乙醇水溶液，原料液的流量为12000kg/h，其中乙醇的质量分数为50%，
            //要求馏出液中的乙醇回收率为80%，釜残液中水的回收率不低于80%，试求馏出液和釜残液的流量与组成。
            //模拟塔设备计算q值，已知用户输入物质为50%质量分数的乙醇和50%质量分数的水，初始温度为6.85摄氏度，常压输入
            List<FluidsList> mixlist = new List<FluidsList>();
            mixlist.Add((FluidsList)Enum.Parse(typeof(FluidsList), ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Lname));
            mixlist.Add((FluidsList)Enum.Parse(typeof(FluidsList), ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Hname));
            List<UnitsNet.Ratio> mixratio = new List<UnitsNet.Ratio>();
            mixratio.Add((50).Percent());
            mixratio.Add((50).Percent());

            //塔入口流股的温度和压力
            Double InTem = ThermoPackageManager.Instance.FinalUnitsInfoDic[ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].unitguidform[0].guid].tempature;
            Double InPre = ThermoPackageManager.Instance.FinalUnitsInfoDic[ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].unitguidform[0].guid].pressure;
            //求出混合物的定压摩尔比热容 kj/(kmol*C)
            Double cpm = CoolPropManager.Instance.returnmixture(mixlist, mixratio, InPre, InTem).SpecificHeat.KilojoulesPerKilogramDegreeCelsius * CoolPropManager.Instance.returnmixture(mixlist, mixratio, InPre, InTem).MolarMass.Value.Value;

            //求出混合物的平均摩尔汽化热 = （混合物在当前压力下完全汽化时的内能-混合物在入口流股处的内能）乘以摩尔质量  kj/kmol
            Double rm = (CoolPropManager.Instance.mixture(mixlist, mixratio, InPre, 100).InternalEnergy.Value - CoolPropManager.Instance.returnmixture(mixlist, mixratio, InPre, InTem).InternalEnergy.Value) * CoolPropManager.Instance.mixture(mixlist, mixratio, InPre, 100).MolarMass.Value.Value;

            //求出原料液的泡点温度 
            Double tb = CoolPropManager.Instance.mixture(mixlist, mixratio, InPre, 0).Temperature.Value;
            Double tf = InTem - 273.15;
            Double q = (rm + cpm * (tb - tf)) / rm;
            //操作回流比
            Double R = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.refluxratio;
            //入口流股的流量等于轻重组分流量之和，kg/h
            Double rate = 0;
            foreach (MaterialsPackage item in ThermoPackageManager.Instance.FinalUnitsInfoDic[ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].unitguidform[0].guid].Materials)
            {
                rate = item.Rate + rate;
            }

            //  MessageBox.Show(q.ToString());

            //求塔设备中组分的平均相对挥发度，用户输入冷凝器压力为100000帕斯卡，再沸器压力为101000帕斯卡，操作回流比为4
            //0.5/摩尔质量（g/mol）
            Double xa = 0.5 / (Convert.ToDouble(CoolPropManager.Instance.Calculate("M", "T", InTem, "P", InPre, ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Lname)) * 1000);
            Double xb = 0.5 / (Convert.ToDouble(CoolPropManager.Instance.Calculate("M", "T", InTem, "P", InPre, ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Hname)) * 1000);
            //xf 为原料液中的轻组分的摩尔分率
            Double xf = xa / (xa + xb);
            //F 为原料液流量（摩尔流量）
            Double F = 12000 / (xf * (Convert.ToDouble(CoolPropManager.Instance.Calculate("M", "T", InTem, "P", InPre, ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Lname)) * 1000) + (1 - xf) * (Convert.ToDouble(CoolPropManager.Instance.Calculate("M", "T", InTem, "P", InPre, ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Hname)) * 1000));
            //D 为塔顶馏出液流量（摩尔流量）
            Double D = F - F * xf + 0.9 * F * xf - 0.9 * F * (1 - xf);
            //W 为塔底釜残液流量（摩尔流量）
            Double W = F * xf - 0.9 * F * xf + 0.9 * F * (1 - xf);
            //𝑥_𝐷  为馏出液中易挥发组分的摩尔分数（已知）
            Double xd = 0.9 * F * xf / D;
            //𝑥_𝑊 为釜残液中易挥发组分的摩尔分数（已知）
            Double xw = (F * xf - D * xd) / W;
            //求出塔顶混合物的组分质量分数 
            List<UnitsNet.Ratio> mixratio1 = new List<UnitsNet.Ratio>();
            mixratio1.Add((ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Lrecover).Percent());
            mixratio1.Add((100 - ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Lrecover).Percent());
            //求出塔顶混合物的露点温度
            Double rooftem = CoolPropManager.Instance.mixture(mixlist, mixratio1, 100000, 100).Temperature.Value + 273.15;
            //塔顶轻组分的饱和蒸汽压
            Double Lroofpre = Convert.ToDouble(CoolPropManager.Instance.Calculate("P", "T", rooftem, "Q", 0, ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Lname));
            //塔顶重组分的饱和蒸汽压
            Double Hroofpre = Convert.ToDouble(CoolPropManager.Instance.Calculate("P", "T", rooftem, "Q", 0, ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Hname));
            //求出塔底混合物的组分质量分数
            List<UnitsNet.Ratio> mixratio2 = new List<UnitsNet.Ratio>();
            mixratio2.Add((ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Hrecover).Percent());
            mixratio2.Add((100 - ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Hrecover).Percent());
            //求出塔底混合物的泡点温度
            Double bottontem = CoolPropManager.Instance.mixture(mixlist, mixratio2, 101000, 0).Temperature.Value + 273.15;
            //塔底轻组分的饱和蒸汽压
            Double Lbottonpre = Convert.ToDouble(CoolPropManager.Instance.Calculate("P", "T", bottontem, "Q", 0, ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Lname));
            //塔底重组分的饱和蒸汽压
            Double Hbottonpre = Convert.ToDouble(CoolPropManager.Instance.Calculate("P", "T", bottontem, "Q", 0, ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Hname));
            //平均相对挥发度
            Double a = ((Lroofpre / Hroofpre) + (Lbottonpre / Hbottonpre)) / 2;
            //芬斯克方程
            Double Nmin = Math.Log(((xd / (1 - xd)) * ((1 - xw) / xw)), 2) / Math.Log(a, 2);
            //恩德伍德公式
            Double Rmin = (1 / (a - 1)) * (xd / xf - a * (1 - xd) / (1 - xf));
            ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Nmin = Nmin;
            ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Rmin = Rmin;
            //求理论塔板数
            Double xq = (xd * (q - 1) + xf * (R + 1)) / (q * (R + 1) - R * (q - 1));
            Double yq = q / (q - 1) * xq - xf / (q - 1);
            Double y = xd;
            //利用相平衡方程和精馏段操作线方程进行逐板计算，直到x<=xq时，改用提馏段操作线方程与相平衡方程继续逐板计算，直到x《=xw为止。
            Double x = y / (y + a * (1 - y));
            int count = 1;
            while (x > xq)
            {
                y = R / (R + 1) * x + xd / (R + 1);
                x = y / (y + a * (1 - y));
                count++;
            }
            ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.Nin = count;
            while (x > xw)
            {
                y = (R * D + q * F) / (R * D + q * F - W) * x - W / (R * D + q * F - W) * xw;
                x = y / (y + a * (1 - y));
                count++;
            }
            ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].dSTWU.N = count;

        }
        #endregion
        #region 压缩机
        public void Compressor(string guid)
        {
            try
            {
                //环境温度
                double T1 = ThermoPackageManager.Instance.FinalUnitsInfoDic[ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].unitguidform[0].guid].tempature;
                //环境压力
                double P1 = ThermoPackageManager.Instance.FinalUnitsInfoDic[ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].unitguidform[0].guid].pressure;
                //压比
                double c = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Compressor.stages / P1;
                //绝热系数
                double xishu = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Compressor.refluxratio;
                //等熵效率
                double xiaolv = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Compressor.condenserpressure;
                //物质的流率
                double Ma = ThermoPackageManager.Instance.FinalUnitsInfoDic[ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].unitguidform[0].guid].Materials[0].Rate;
                //获取物性数据
                #region 抽象处理
                FluidsList num = new FluidsList();
                num = (FluidsList)Enum.GetValues(typeof(FluidsList)).GetValue(ThermoPackageManager.Instance.FinalUnitsInfoDic[ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].unitguidform[0].guid].Materials[0].index);
                double ca = new SharpProp.Fluid(num).WithState(Input.Pressure((P1).Pascals()), Input.Temperature((T1).Kelvins())).SpecificHeat.JoulesPerKilogramKelvin;
                //double ca = CoolPropManager.Instance.Cp(P1, T1, ThermoPackageManager.Instance.FinalUnitsInfoDic[ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].unitguidform[0].guid].Materials[0].index);
                #endregion
                //Aspen Plus物性数值
                //double ca = 29045.8 / 28.950908714;
                Double result = T1 * (Math.Pow(c, ((xishu - 1) / xishu - 1)) / xiaolv + 1);
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Compressor.Rmin = result;
                Double Wc = Ma * ca * T1 * (Math.Pow(c, ((xishu - 1) / xishu - 1))) / xiaolv;
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Compressor.Nmin = Wc;

            }
            catch(Exception ex)
            {
                throw (ex);
            }
        }
        #endregion
        #region CSTR模型计算
        public void CSTR(string guid)
        {
            try
            {
                //进料流量L/min
                double R1 = ThermoPackageManager.Instance.FinalUnitsInfoDic[ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].unitguidform[0].guid].Materials[0].Rate;
                //进料温度K
                double T1 = ThermoPackageManager.Instance.FinalUnitsInfoDic[ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].unitguidform[0].guid].tempature;
                //进料浓度mol/L
                double C1 = 10;
                //反应热
                double fanyinre = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.fanyingre;
                //比热容
                double birerong = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.birerong;
                //密度
                double midu = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.midu;
                //指数因子
                double zhishuyinzi = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.zhishuyinzi;
                //速率常数
                double sulvchangshu = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.sulvchangshu;
                //热传递项
                double rechuandixiang = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.rechuandixiang;
                //反应器容积
                double fanyingqirongji = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.fanyingqirongji;
                //冷凝器温度
                double lenqueji = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.lenqueji;
                //初始状态数组（物质的量初始值及反应器温度初始值）
                double[] x = new double[2];
                x[0] = 0;
                x[1] = T1;
                //判断CSTR是否为OPC调节状态
                if (ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.OPC == true)
                {
                    double endtime = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time / 60;
                    //获取冷却剂温度
                    double OPCvalue = Convert.ToDouble(OPCManager.Instance.OPCAttributeDic["127.0.0.1"].OPCList[ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.index - 1].Value);
                    double[] temp1 = new double[Convert.ToInt32(61 - ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time)];
                    double[] temp2 = new double[Convert.ToInt32(61 - ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time)];
                    temp1 = RungeKuttafunction(Convert.ToInt32(ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time),x, lenqueji, R1, T1, C1, birerong, fanyinre, midu, zhishuyinzi, sulvchangshu, rechuandixiang, fanyingqirongji, endtime)[0];
                    temp2 = RungeKuttafunction(Convert.ToInt32(ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time),x, lenqueji, R1, T1, C1, birerong, fanyinre, midu, zhishuyinzi, sulvchangshu, rechuandixiang, fanyingqirongji, endtime)[1];
                    for (int i = 0; i < ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time; i++)
                    {
                        //物质浓度数组
                        ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Rmin[i] = temp1[i];
                        //反应器温度数组
                        ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Xmin[i] = temp2[i];
                        //
                        ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Nmin[i] = temp2[i];
                    }
                    //初始值为上一阶段龙格库塔算法的终止值
                    x[0] = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Rmin[Convert.ToInt32(ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time)-1];
                    x[1] = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Xmin[Convert.ToInt32(ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time)-1];
                    double[] temp3 = new double[Convert.ToInt32(62 - ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time)];
                    double[] temp4 = new double[Convert.ToInt32(62 - ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time)];
                    temp3 = RungeKuttafunction(Convert.ToInt32(62-ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time),x, OPCvalue, R1, T1, C1, birerong, fanyinre, midu, zhishuyinzi, sulvchangshu, rechuandixiang, fanyingqirongji, endtime)[0];
                    temp4 = RungeKuttafunction(Convert.ToInt32(62-ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time),x, OPCvalue, R1, T1, C1, birerong, fanyinre, midu, zhishuyinzi, sulvchangshu, rechuandixiang, fanyingqirongji, endtime)[1];
                    double[] temp5 = new double[Convert.ToInt32(62 - ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time)];
                    temp5 = RungeKuttafunction(Convert.ToInt32(62 - ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time), x, lenqueji, R1, T1, C1, birerong, fanyinre, midu, zhishuyinzi, sulvchangshu, rechuandixiang, fanyingqirongji, endtime)[1];
                    for (int j = 1; j < 62 - ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time; j++)
                    {
                        //物质浓度数组
                        ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Rmin[Convert.ToInt32(ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time+j-1)] = temp3[j];
                        //反应器温度数组
                        ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Xmin[Convert.ToInt32(ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time+j-1)] = temp4[j];
                        //反应器温度数组
                        ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Nmin[Convert.ToInt32(ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.time + j - 1)] = temp5[j];
                    }
                }
                else
                {
                    //物质浓度数组
                    ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Rmin = RungeKuttafunction(61,x, lenqueji, R1, T1, C1, birerong, fanyinre, midu, zhishuyinzi, sulvchangshu, rechuandixiang, fanyingqirongji, 1.0)[0];
                    //反应器温度数组
                    ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].CSTR.Nmin = RungeKuttafunction(61,x, lenqueji, R1, T1, C1, birerong, fanyinre, midu, zhishuyinzi, sulvchangshu, rechuandixiang, fanyingqirongji, 1.0)[1];
                }
            }
            catch (Exception err)
            {
                throw (err);
            }
        }
        #region CSTR模型下的龙格库塔求解微分方程组
        public double[][] RungeKuttafunction(int N,double[] x, double V, double R1, double T1, double C1, double birerong, double fanyinre, double midu, double zhishuyinzi, double sulvchangshu, double rechuandixiang, double fanyingqirongji, double time)
        {
            //int N = 61;
            int M = 40;
            MathNet.Numerics.LinearAlgebra.Vector<double> y0 = MathNet.Numerics.LinearAlgebra.Vector<double>.Build.Dense(x);
            Func<double, MathNet.Numerics.LinearAlgebra.Vector<double>, MathNet.Numerics.LinearAlgebra.Vector<double>> der = DerivativeMaker(V, R1, T1, C1, birerong, fanyinre, midu, zhishuyinzi, sulvchangshu, rechuandixiang, fanyingqirongji);
            //调用四阶龙格库塔法
            MathNet.Numerics.LinearAlgebra.Vector<double>[] res = RungeKutta.FourthOrder(y0, 0, time, N, der);
            double[] F1 = new double[N];
            double[] F2 = new double[N];
            for (int i = 0; i < N; i++)
            {
                double[] temp = res[i].ToArray();
                F1[i] = temp[0];
                F2[i] = temp[1];
            }
            double[] Y = new double[2];
            Y[0] = F1[N-1];
            Y[1] = F2[N-1];

            double[][] num = new double[2][];
            num[0] = F1;
            num[1] = F2;
            return num;
        }
        static Func<double, MathNet.Numerics.LinearAlgebra.Vector<double>, MathNet.Numerics.LinearAlgebra.Vector<double>> DerivativeMaker(double V, double R1, double T1, double C1, double birerong, double fanyinre, double midu, double zhishuyinzi, double sulvchangshu, double rechuandixiang, double fanyingqirongji)
        {
            return (t, Z) =>
            {
                double[] A = Z.ToArray();
                double F1 = A[0];
                double F2 = A[1];
                return MathNet.Numerics.LinearAlgebra.Vector<double>.Build.Dense(new[] {
                R1/fanyingqirongji*(C1-F1)-F1*sulvchangshu*Math.Exp(-zhishuyinzi/F2),
                R1/fanyingqirongji*(T1-F2)+(rechuandixiang/(midu*birerong*fanyingqirongji))*(V-F2)+fanyinre/(birerong*midu)*F1*sulvchangshu*Math.Exp(-zhishuyinzi/F2)
            }); ;
            };
        }
        #endregion
        #endregion
        #region 扩展模块计算
        public string ExtendModule(string guid, string data)
        {
            try
            {
                //创建Lua虚拟机对象
                var state = new Lua();
                TestClass obj = new TestClass();
                //定义Lua函数，将其与C#函数绑定，便于用户调用CoolProp物性数据库中的数据。
                state.RegisterFunction("MolarDensity", obj, obj.GetType().GetMethod("MolarDensity"));
                //获取四阶龙格库塔算法的开放接口
                state.RegisterFunction("Run", obj, obj.GetType().GetMethod("Run"));
                state.RegisterFunction("ConvertToCSharpStringArray", obj, obj.GetType().GetMethod("ConvertToCSharpStringArray"));
                state.RegisterFunction("ConvertToCSharpDoubleArray", obj, obj.GetType().GetMethod("ConvertToCSharpDoubleArray"));
                //获取二维数组转换的开放接口
                state.RegisterFunction("ConvertLuaTableToDoubleArray", obj, obj.GetType().GetMethod("ConvertLuaTableToDoubleArray"));
                //SaveExcel
                state.RegisterFunction("SaveExcel", obj, obj.GetType().GetMethod("SaveExcel"));
                //六集总模型系数求解接口
                state.RegisterFunction("PredictParameters", obj, obj.GetType().GetMethod("PredictParameters"));
                state.RegisterFunction("ConvertToDoubleArray", obj, obj.GetType().GetMethod("ConvertToDoubleArray"));
                state.DoString(data);
                var scriptFunc = state["ScriptFunc"] as LuaFunction;
                // 定义一个字典参数，用于存储输入流股的物质数据
                Dictionary<string, double[]> dictArgs = new Dictionary<string, double[]>();
                double[] materials = new double[2];
                //获取前缀设备的物质
                if (ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].unitguidform.Count != 0)
                {
                    foreach (MaterialsPackage item in ThermoPackageManager.Instance.FinalUnitsInfoDic[ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].unitguidform[0].guid].Materials)
                    {
                        materials[0] = item.Rate;
                        materials[1] = item.Mole;
                        dictArgs.Add(item.Name, materials);
                    }
                }
                ////创建一个LuaTable类型
                state.NewTable("myArray");
                //// 将字典参数转换成Lua的Table
                LuaTable tableArgs = state.GetTable("myArray");
                foreach (var pair in dictArgs)
                {
                    tableArgs[pair.Key] = pair.Value;
                }
                // 将tableArgs字典作为参数传递给Lua脚本函数
                var funcRes = scriptFunc.Call(tableArgs).First();
                //var funcRes = scriptFunc.Call().First(); 
                //var funcRes = scriptFunc.Call("DMOLAR", "T", "P", "Water", 500, 101325).First();
                //文本框输出函数结果
                return $"Func result:{funcRes}";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        #endregion
        #region 流程模拟模块数据传输
        public Boolean UnitMaterialTransfor(string guid)
        {
            //如果模块前溯模块数不为零，进行反应数据计算
            if (ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].unitguidform.Count != 0)
            {
                foreach (ConnectorModel item in ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].unitguidform)
                {
                    foreach (MaterialsPackage material in ThermoPackageManager.Instance.FinalUnitsInfoDic[item.guid].Materials)
                    {
                        ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Materials.Add(material);
                    }
                }
            }
            return true;
        }
        #endregion
        #region 可供Lua调用的开放方法
        class TestClass
        {
            public Double MolarDensity(String A, String B, String C, String D, Double num1, Double num2)
            {
                Double result = SharpProp.CoolProp.PropsSI(A, B, num1, C, num2, D);
                return result;
            }
            //混合物定温定压下的物性集合
            public Mixture returnmixture(List<FluidsList> mixlist, List<UnitsNet.Ratio> mixratio, Double pressure, Double temperature)
            {
                var mixture = new Mixture(mixlist, mixratio).WithState(Input.Pressure((pressure).Pascals()), Input.Temperature((temperature).Kelvins()));
                return mixture;
            }
            //质量分数不同的混合物的气液质量比例不同时定温定压力下的物性集合
            public Mixture mixture(List<FluidsList> mixlist, List<UnitsNet.Ratio> mixratio, Double pressure, Double percent)
            {
                var mixture = new Mixture(mixlist, mixratio).WithState(Input.Pressure((pressure).Pascals()), Input.Quality((percent).Percent()));
                //输出温度
                return mixture;
            }
            //保存二维浮点型数组到excel表中，并存储在桌面
            public void SaveExcel(double[][] Num)
            {
                // 创建工作簿对象
                IWorkbook workbook = new XSSFWorkbook();
                // 创建工作表对象
                ISheet worksheet = workbook.CreateSheet("Sheet1");
                // 将数据写入 Excel 工作表
                for (int i = 0; i < Num.GetLength(0); i++)
                {
                    IRow row = worksheet.CreateRow(i);
                    for (int j = 0; j < Num[0].Length; j++)
                    {
                        ICell cell = row.CreateCell(j);
                        cell.SetCellValue(Num[i][j]);
                    }
                }
                // 保存工作簿到文件
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string filePath = Path.Combine(desktopPath, "扩展数据.xlsx");
                using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                {
                    workbook.Write(fs);
                }
            }
            //开放的龙格库塔方法(变量名数组、步长、初始值数组、公式)
            public double[] Run(string[] A, int N, double endtime, Double[] B, string[] C)
            {
                // Vector<double> y0 = Vector<double>.Build.Dense(new[] { -7.0 / 4.0, 55.0 / 8.0 });
                double[] result = new double[A.Length];
                for (int i = 0; i < result.Length; i++)
                {
                    result[i] = B[i];
                }
                MathNet.Numerics.LinearAlgebra.Vector<double> y0 = MathNet.Numerics.LinearAlgebra.Vector<double>.Build.Dense(B);
                Func<double, MathNet.Numerics.LinearAlgebra.Vector<double>, MathNet.Numerics.LinearAlgebra.Vector<double>> der = DerivativeMaker(A, result, C);

                MathNet.Numerics.LinearAlgebra.Vector<double>[] res = RungeKutta.FourthOrder(y0, 0, endtime, N, der);
                double[] sum = new double[A.Length];
                for (int i = 0; i < N; i++)
                {
                    double[] temp = res[i].ToArray();
                    for (int j = 0; j < A.Length; j++)
                    {
                        sum[j] = temp[j];
                    }
                }
                return sum;
            }
            public Func<double, MathNet.Numerics.LinearAlgebra.Vector<double>, MathNet.Numerics.LinearAlgebra.Vector<double>> DerivativeMaker(string[] A, double[] result, string[] C)
            {
                return (t, Z) =>
                {
                    result = Z.ToArray();
                    double[] vs = new double[C.Length];
                    for (int i = 0; i < C.Length; i++)
                    {
                        Dictionary<string, double> variables = new Dictionary<string, double>();
                        for (int j = 0; j < A.Length; j++)
                        {
                            variables.Add(A[j], result[j]);
                        }
                        double num = EvaluateMathExpression(C[i], variables);
                        vs[i] = num;
                    }
                    return MathNet.Numerics.LinearAlgebra.Vector<double>.Build.Dense(vs);
                };
            }
            // 将Lua table转换为C# string数组
            public static string[] ConvertToCSharpStringArray(LuaTable result)
            {
                List<string> stringList = new List<string>();
                foreach (var kvp in result.Values)
                {
                    stringList.Add((string)kvp);
                }
                return stringList.ToArray();
            }
            // 将Lua table转换为C# double数组
            public static double[] ConvertToCSharpDoubleArray(LuaTable result)
            {
                List<double> doubleList = new List<double>();
                foreach (var kvp in result.Values)
                {
                    doubleList.Add((Double)kvp);
                }
                return doubleList.ToArray();
            }
            //将Lua table转换为C# double[][]类型
            public static double[][] ConvertLuaTableToDoubleArray(LuaTable result)
            {
                // 获取二维数组的行数和列数
                double[][] cSharpArray = new double[result.Keys.Count][];
                int i = 0;
                foreach (LuaTable kvp in result.Values)
                {
                    cSharpArray[i] = ConvertToCSharpDoubleArray(kvp);
                    i++;
                }
                return cSharpArray;
            }
            public static double[][] ConvertToDoubleArray(LuaTable result)
            {
                // 获取二维数组的行数和列数
                double[][] cSharpArray = new double[result.Keys.Count][];
                int i = 0;
                foreach (double[] kvp in result.Values)
                {
                    cSharpArray[i] = kvp;
                    i++;
                }
                return cSharpArray;
            }
            //粒子群结合龙格库塔求解微分方程组参数(最大循环次数、满意误差)
            public double[] PredictParameters(double a, double b)
            {
                // 执行长时间的计算操作
                PSO pso = new PSO(swarmSize: 100, maxIterations: Convert.ToInt32(a), FunctionTolerance: b, positionRange: new double[] { 721.5826701, 739.3401364, 362.752419, 77.17715127, 14.42191351, 186.9482018, 5.147248704, 7.846330089, 25, 75.36249574, 12.90745065, 25, 4.810491577, 2.434439551, 1500.637783, 1232.233561, 604.587365, 128.6285854, 24.03652252, 311.5803364, 8.57874784, 13.07721682, 150, 125.6041596, 21.51241775, 150, 8.017485962, 4.057399252 }, // 参数范围
                inertiaWeight: 0.7, cognitiveWeight: 1.49, socialWeight: 1.49);
                double[] predictedParameters = pso.Solve(ObjectiveFunction);
                double[] result = new double[14];
                for (int i = 0; i < predictedParameters.Length; i++)
                {
                    result[i] = predictedParameters[i];
                }
                return result;
            }
            private double ObjectiveFunction(double[] parameters)
            {
                double k1 = parameters[0];
                double k2 = parameters[1];
                double k3 = parameters[2];
                double k4 = parameters[3];
                double k5 = parameters[4];
                double k6 = parameters[5];
                double k7 = parameters[6];
                double k8 = parameters[7];
                double k9 = parameters[8];
                double k10 = parameters[9];
                double k11 = parameters[10];
                double k12 = parameters[11];
                double k13 = parameters[12];
                double k14 = parameters[13];
                double fitError = 0.0;
                double[] Data1 = { 0, 0.2270, 0.2972, 0.1775, 0.0385, 0 };
                double[] Data2 = { 0, 0.2244, 0.3066, 0.1853, 0.0401, 0 };
                double[] Data3 = { 0, 0.2102, 0.3405, 0.2157, 0.0463, 0 };
                double[] Data4 = { 0, 0.2224, 0.3138, 0.1913, 0.0413, 0 };
                double[] Data5 = { 0, 0.2121, 0.3349, 0.2106, 0.0452, 0 };
                double[] Data6 = { 0, 0.2216, 0.3164, 0.1936, 0.0417, 0 };
                double[] Data7 = { 0, 0.2132, 0.3322, 0.2081, 0.0447, 0 };
                double[] Data8 = { 0, 0.2211, 0.3182, 0.1949, 0.0419, 0 };
                double[] Data9 = { 0, 0.2231, 0.3104, 0.1885, 0.0407, 0 };
                double[] Data10 = { 0, 0.2248, 0.3034, 0.1827, 0.0395, 0 };
                double[] Data11 = { 0, 0.2241, 0.3062, 0.1850, 0.0400, 0 };
                double[] Data12 = { 0, 0.2248, 0.3034, 0.1827, 0.0405, 0 };
                double[] Data13 = { 0, 0.2232, 0.3093, 0.1876, 0.0395, 0 };
                double[] Data14 = { 0, 0.2255, 0.3007, 0.1804, 0.0405, 0 };
                double[] Data15 = { 0, 0.2213, 0.3165, 0.1936, 0.0390, 0 };

                // 计算方程的解，并计算拟合误差
                double[] predicted1 = RungeKuttafunction(parameters, 535, 240.00, 8.06, 1.57);
                double[] predicted2 = RungeKuttafunction(parameters, 535, 240.86, 8.16, 1.53);
                double[] predicted3 = RungeKuttafunction(parameters, 535, 265.71, 8.51, 1.52);
                double[] predicted4 = RungeKuttafunction(parameters, 535, 241.71, 8.23, 1.50);
                double[] predicted5 = RungeKuttafunction(parameters, 535, 264.86, 8.45, 1.53);
                double[] predicted6 = RungeKuttafunction(parameters, 535, 242.57, 8.26, 1.49);
                double[] predicted7 = RungeKuttafunction(parameters, 535, 264.00, 8.42, 1.53);
                double[] predicted8 = RungeKuttafunction(parameters, 535, 243.43, 8.27, 1.48);
                double[] predicted9 = RungeKuttafunction(parameters, 535, 244.57, 10.03, 1.47);
                double[] predicted10 = RungeKuttafunction(parameters, 535, 246.00, 8.12, 1.54);
                double[] predicted11 = RungeKuttafunction(parameters, 535, 245.14, 8.15, 1.53);
                double[] predicted12 = RungeKuttafunction(parameters, 535, 246.00, 8.12, 1.54);
                double[] predicted13 = RungeKuttafunction(parameters, 535, 246.86, 8.18, 1.52);
                double[] predicted14 = RungeKuttafunction(parameters, 535, 247.71, 8.08, 1.55);
                double[] predicted15 = RungeKuttafunction(parameters, 535, 248.57, 8.26, 1.49);

                for (int i = 1; i < 5; i++)
                {
                    fitError += (Math.Abs((predicted1[i] - Data1[i]) / Data1[i]) + Math.Abs((predicted2[i] - Data2[i]) / Data2[i]) + Math.Abs((predicted3[i] - Data3[i]) / Data3[i]) + Math.Abs((predicted4[i] - Data4[i]) / Data4[i]) + Math.Abs((predicted5[i] - Data5[i]) / Data5[i]) + Math.Abs((predicted6[i] - Data6[i]) / Data6[i]) + Math.Abs((predicted7[i] - Data7[i]) / Data7[i]) + Math.Abs((predicted8[i] - Data8[i]) / Data8[i]) + Math.Abs((predicted9[i] - Data9[i]) / Data9[i]) + Math.Abs((predicted10[i] - Data10[i]) / Data10[i]) + Math.Abs((predicted11[i] - Data11[i]) / Data11[i]) + Math.Abs((predicted12[i] - Data12[i]) / Data12[i]) + Math.Abs((predicted13[i] - Data13[i]) / Data13[i]) + Math.Abs((predicted14[i] - Data14[i]) / Data14[i]) + Math.Abs((predicted15[i] - Data15[i]) / Data15[i])) / 60;
                }
                return fitError;
            }
            #endregion
        #region 重油催化裂化六集总模型的龙格库塔法求解微分方程组
            public double[] RungeKuttafunction(double[] parameters, double T, double P, double Rco, double Tc)
            {
                int N = 4001;
                int M = 40;
                MathNet.Numerics.LinearAlgebra.Vector<double> y0 = MathNet.Numerics.LinearAlgebra.Vector<double>.Build.Dense(new[] { 1.0, 0, 0, 0, 0, 0 });
                Func<double, MathNet.Numerics.LinearAlgebra.Vector<double>, MathNet.Numerics.LinearAlgebra.Vector<double>> der = DerivativeMaker(parameters, T, P, Rco, Tc);
                //调用四阶龙格库塔法
                MathNet.Numerics.LinearAlgebra.Vector<double>[] res = RungeKutta.FourthOrder(y0, 0, M, N, der);
                double[] F1 = new double[N];
                double[] F2 = new double[N];
                double[] F3 = new double[N];
                double[] F4 = new double[N];
                double[] F5 = new double[N];
                double[] F6 = new double[N];
                double[] F7 = new double[N];
                for (int i = 0; i < N; i++)
                {
                    double[] temp = res[i].ToArray();
                    F1[i] = temp[0];
                    F2[i] = temp[1];
                    F3[i] = temp[2];
                    F4[i] = temp[3];
                    F5[i] = temp[4];
                    F6[i] = temp[5];
                    F7[i] = i * 0.01;
                }
                double[] Y = new double[32];
                Y[0] = F1[4000];
                Y[1] = F2[4000];
                Y[2] = F3[4000];
                Y[3] = F4[4000];
                Y[4] = F5[4000];
                Y[5] = F6[4000];
                return Y;
            }
            static Func<double, MathNet.Numerics.LinearAlgebra.Vector<double>, MathNet.Numerics.LinearAlgebra.Vector<double>> DerivativeMaker(double[] X, double T, double P, double Rco, double Tc)
            {
                return (t, Z) =>
                {
                    double[] A = Z.ToArray();
                    double F1 = A[0];
                    double F2 = A[1];
                    double F3 = A[2];
                    double F4 = A[3];
                    double F5 = A[4];
                    double F6 = A[5];
                    return MathNet.Numerics.LinearAlgebra.Vector<double>.Build.Dense(new[] {
                Math.Exp(-X[12] * 1.177891) * 1 / (1 + X[13] * 0.22) * (P * 1 / (F1/800+ F2/240+ F3/120+ F4/48+ F5/29+ F6/12)) / (8.314 * (T + 273)) * Rco * Tc * (-1)*(X[0]+X[1]+X[2]+X[3]+X[4])*F1*F1/40,
                Math.Exp(-X[12] * 1.177891) * 1 / (1 + X[13] * 0.22) * (P * 1 / (F1/800+ F2/240+ F3/120+ F4/48+ F5/29+ F6/12)) / (8.314 * (T + 273)) * Rco * Tc * (X[0]* F1 * F1 - (X[5] + X[6] + X[7] +X[8]) * F2)/ 40,
                Math.Exp(-X[12] * 1.177891) * 1 / (1 + X[13] * 0.22) * (P * 1 / (F1/800+ F2/240+ F3/120+ F4/48+ F5/29+ F6/12)) / (8.314 * (T + 273)) * Rco * Tc * (X[1] * F1 * F1 + X[5] * F2 - (X[9] + X[10] + X[11]) * F3) / 40,
                Math.Exp(-X[12] * 1.177891) * 1 / (1 + X[13] * 0.22) * (P * 1 / (F1/800+ F2/240+ F3/120+ F4/48+ F5/29+ F6/12)) / (8.314 * (T + 273)) * Rco * Tc * (X[2] * F1 *F1 +X[6] * F2 + X[9] * F3) / 40,
                Math.Exp(-X[12] * 1.177891) * 1 / (1 + X[13] * 0.22) * (P * 1 / (F1/800+ F2/240+ F3/120+ F4/48+ F5/29+ F6/12)) / (8.314 * (T + 273)) * Rco * Tc * (X[3] * F1 *F1+ X[7] * F2 + X[10] * F3) / 40,
                Math.Exp(-X[12] * 1.177891) * 1 / (1 + X[13] * 0.22) * (P * 1 / (F1/800+ F2/240+ F3/120+ F4/48+ F5/29+ F6/12)) / (8.314 * (T + 273)) * Rco * Tc * (X[4] * F1* F1 + X[8] * F2 + X[11] * F3) / 40
            }); ;
                };
            }
            #endregion
        }
        #region 字符串转公式预处理
        public static double EvaluateMathExpression(string expression, Dictionary<string, double> variableMap)
        {
            SymbolicExpression symExpression = Infix.ParseOrThrow(expression);

            foreach (var variable in variableMap)
            {
                symExpression = symExpression.Substitute(variable.Key, variable.Value);
            }
            IDictionary<string, FloatingPoint> variables = new Dictionary<string, FloatingPoint>();
            double result = symExpression.Evaluate(variables).RealValue;

            return result;
        }
        #endregion
    }
}
