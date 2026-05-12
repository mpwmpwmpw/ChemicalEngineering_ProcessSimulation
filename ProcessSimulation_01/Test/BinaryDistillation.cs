using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathNet.Numerics.OdeSolvers;

namespace DiagramDemo.BLL
{
    public class BinaryDistillation
    {
        #region 二元精馏降阶非线性模型变化数据
        public double[][] Solve()
        {
            // 参数
            double rr = 0.7; // 回流比
            double Feed = 2.0; //进料流量 (mol/min)
            double x_Feed = 0.5; // 进料的摩尔分数
            double vol = 1.6; // 相对挥发度
            double atray = 0.25; // 冷凝器中的总摩尔滞留量
            double acond = 0.5; // 每个塔盘上的总摩尔滞留量
            double areb = 0.1; // 再沸器中的总摩尔滞留量

            // 各板数上的A组分摩尔分率数组
            double[] x = new double[32]; // mole fraction of component A

            // 中间变量
            double D; // 馏出物流量 (mol/min)
            double L; // 精馏段中液体的流量 (mol/min)
            double V; // 塔中的蒸汽流量 (mol/min)
            double FL; // 汽提段中液体的流速 (mol/min)
            double[] y = new double[32]; //组分A的蒸汽摩尔分数
            double[][] sum = new double[32][];
            for (int i = 0; i < 32; i++)
            {
                sum[i] = new double[601];
            }
            x = new double[] { 0.93541941614016, 0.90052553715795, 0.86229645132283, 0.82169940277993, 0.77999079584355, 0.73857168629759, 0.69880490932694, 0.66184253445732, 0.62850777645505, 0.59925269993058, 0.57418567956453, 0.55314422743545, 0.53578454439850, 0.52166550959767, 0.51031495114413, 0.50127509227528, 0.49412891686784, 0.48544992019184, 0.47420248108803, 0.45980349896163, 0.44164297270225, 0.41919109776836, 0.39205549194059, 0.36024592617390, 0.32407993023343, 0.28467681591738, 0.24320921343484, 0.20181568276528, 0.16177269003094, 0.12514970961746, 0.09245832612765, 0.06458317697321 };
            //计算中间产品
            for (int j = 0; j < 601; j++)
            {
                D = 0.5 * Feed;//1.0
                L = rr * D;//0.7
                V = L + D;//1.7
                FL = Feed + L;//2.7   
                for (int i = 0; i < y.Length; i++)
                {
                    y[i] = x[i] * vol / (1 + (vol - 1) * x[i]);
                }
                double[][] cot = RungeKuttafunction(x, y, V, acond, atray, areb, Feed, x_Feed, FL, D, L);
                for (int n = 0; n < 32; n++)
                {
                    x[n] = cot[n][60];
                    sum[n][j] = cot[n][60];
                }
            }
            return sum;
        }
        #endregion
        #region 二元精馏降阶非线性模型的龙格库塔求解
        public double[][] RungeKuttafunction(double[] x, double[] y, double V, double acond, double atray, double areb, double Feed, double x_Feed, double FL, double D, double L)
        {
            int N = 61;
            int M = 40;
            MathNet.Numerics.LinearAlgebra.Vector<double> y0 = MathNet.Numerics.LinearAlgebra.Vector<double>.Build.Dense(x);
            Func<double, MathNet.Numerics.LinearAlgebra.Vector<double>, MathNet.Numerics.LinearAlgebra.Vector<double>> der = DerivativeMaker(y, V, acond, atray, areb, Feed, x_Feed, FL, D, L);
            //调用四阶龙格库塔法
            MathNet.Numerics.LinearAlgebra.Vector<double>[] res = RungeKutta.FourthOrder(y0, 0, 0.1, N, der);
            double[] F1 = new double[N];
            double[] F2 = new double[N];
            double[] F3 = new double[N];
            double[] F4 = new double[N];
            double[] F5 = new double[N];
            double[] F6 = new double[N];
            double[] F7 = new double[N];
            double[] F8 = new double[N];
            double[] F9 = new double[N];
            double[] F10 = new double[N];
            double[] F11 = new double[N];
            double[] F12 = new double[N];
            double[] F13 = new double[N];
            double[] F14 = new double[N];
            double[] F15 = new double[N];
            double[] F16 = new double[N];
            double[] F17 = new double[N];
            double[] F18 = new double[N];
            double[] F19 = new double[N];
            double[] F20 = new double[N];
            double[] F21 = new double[N];
            double[] F22 = new double[N];
            double[] F23 = new double[N];
            double[] F24 = new double[N];
            double[] F25 = new double[N];
            double[] F26 = new double[N];
            double[] F27 = new double[N];
            double[] F28 = new double[N];
            double[] F29 = new double[N];
            double[] F30 = new double[N];
            double[] F31 = new double[N];
            double[] F32 = new double[N];
            for (int i = 0; i < N; i++)
            {
                double[] temp = res[i].ToArray();
                F1[i] = temp[0];
                F2[i] = temp[1];
                F3[i] = temp[2];
                F4[i] = temp[3];
                F5[i] = temp[4];
                F6[i] = temp[5];
                F7[i] = temp[6];
                F8[i] = temp[7];
                F9[i] = temp[8];
                F10[i] = temp[9];
                F11[i] = temp[10];
                F12[i] = temp[11];
                F13[i] = temp[12];
                F14[i] = temp[13];
                F15[i] = temp[14];
                F16[i] = temp[15];
                F17[i] = temp[16];
                F18[i] = temp[17];
                F19[i] = temp[18];
                F20[i] = temp[19];
                F21[i] = temp[20];
                F22[i] = temp[21];
                F23[i] = temp[22];
                F24[i] = temp[23];
                F25[i] = temp[24];
                F26[i] = temp[25];
                F27[i] = temp[26];
                F28[i] = temp[27];
                F29[i] = temp[28];
                F30[i] = temp[29];
                F31[i] = temp[30];
                F32[i] = temp[31];
            }
            double[] Y = new double[32];
            Y[0] = F1[60];
            Y[1] = F2[60];
            Y[2] = F3[60];
            Y[3] = F4[60];
            Y[4] = F5[60];
            Y[5] = F6[60];
            Y[6] = F7[60];
            Y[7] = F8[60];
            Y[8] = F9[60];
            Y[9] = F10[60];
            Y[10] = F11[60];
            Y[11] = F12[60];
            Y[12] = F13[60];
            Y[13] = F14[60];
            Y[14] = F15[60];
            Y[15] = F16[60];
            Y[16] = F17[60];
            Y[17] = F18[60];
            Y[18] = F19[60];
            Y[19] = F20[60];
            Y[20] = F21[60];
            Y[21] = F22[60];
            Y[22] = F23[60];
            Y[23] = F24[60];
            Y[24] = F25[60];
            Y[25] = F26[60];
            Y[26] = F27[60];
            Y[27] = F28[60];
            Y[28] = F29[60];
            Y[29] = F30[60];
            Y[30] = F31[60];
            Y[31] = F32[60];

            double[][] num = new double[32][];
            num[0] = F1;
            num[1] = F2;
            num[2] = F3;
            num[3] = F4;
            num[4] = F5;
            num[5] = F6;
            num[6] = F7;
            num[7] = F8;
            num[8] = F9;
            num[9] = F10;
            num[10] = F11;
            num[11] = F12;
            num[12] = F13;
            num[13] = F14;
            num[14] = F15;
            num[15] = F16;
            num[16] = F17;
            num[17] = F18;
            num[18] = F19;
            num[19] = F20;
            num[20] = F21;
            num[21] = F22;
            num[22] = F23;
            num[23] = F24;
            num[24] = F25;
            num[25] = F26;
            num[26] = F27;
            num[27] = F28;
            num[28] = F29;
            num[29] = F30;
            num[30] = F31;
            num[31] = F32;
            return num;
        }
        static Func<double, MathNet.Numerics.LinearAlgebra.Vector<double>, MathNet.Numerics.LinearAlgebra.Vector<double>> DerivativeMaker(double[] y, double V, double acond, double atray, double areb, double Feed, double x_Feed, double FL, double D, double L)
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
                double F7 = A[6];
                double F8 = A[7];
                double F9 = A[8];
                double F10 = A[9];
                double F11 = A[10];
                double F12 = A[11];
                double F13 = A[12];
                double F14 = A[13];
                double F15 = A[14];
                double F16 = A[15];
                double F17 = A[16];
                double F18 = A[17];
                double F19 = A[18];
                double F20 = A[19];
                double F21 = A[20];
                double F22 = A[21];
                double F23 = A[22];
                double F24 = A[23];
                double F25 = A[24];
                double F26 = A[25];
                double F27 = A[26];
                double F28 = A[27];
                double F29 = A[28];
                double F30 = A[29];
                double F31 = A[30];
                double F32 = A[31];
                return MathNet.Numerics.LinearAlgebra.Vector<double>.Build.Dense(new[] {
                 V * (y[1] - F1) / acond,
                 (L * (F1 - F2) - V * (y[1] - y[2])) / atray,
                 (L * (F2 - F3) - V * (y[2] - y[3])) / atray,
                 (L * (F3 - F4) - V * (y[3] - y[4])) / atray,
                 (L * (F4 - F5) - V * (y[4] - y[5])) / atray,
                 (L * (F5 - F6) - V * (y[5] - y[6])) / atray,
                 (L * (F6 - F7) - V * (y[6] - y[7])) / atray,
                 (L * (F7 - F8) - V * (y[7] - y[8])) / atray,
                 (L * (F8 - F9) - V * (y[8] - y[9])) / atray,
                 (L * (F9 - F10) - V * (y[9] - y[10])) / atray,
                 (L * (F10 - F11) - V * (y[10] - y[11])) / atray,
                 (L * (F11 - F12) - V * (y[11] - y[12])) / atray,
                 (L * (F12 - F13) - V * (y[12] - y[13])) / atray,
                 (L * (F13 - F14) - V * (y[13] - y[14])) / atray,
                 (L * (F14 - F15) - V * (y[14] - y[15])) / atray,
                 (L * (F15 - F16) - V * (y[15] - y[16])) / atray,
                 (Feed * x_Feed + L * F16 - FL * F17 - V * (y[16] - y[17])) / atray,
                 (FL * (F17 - F18) - V * (y[17] - y[18])) / atray,
                 (FL * (F18 - F19) - V * (y[18] - y[19])) / atray,
                 (FL * (F19 - F20) - V * (y[19] - y[20])) / atray,
                 (FL * (F20 - F21) - V * (y[20] - y[21])) / atray,
                 (FL * (F21 - F22) - V * (y[21] - y[22])) / atray,
                 (FL * (F22 - F23) - V * (y[22] - y[23])) / atray,
                 (FL * (F23 - F24) - V * (y[23] - y[24])) / atray,
                 (FL * (F24 - F25) - V * (y[24] - y[25])) / atray,
                 (FL * (F25 - F26) - V * (y[25] - y[26])) / atray,
                 (FL * (F26 - F27) - V * (y[26] - y[27])) / atray,
                 (FL * (F27 - F28) - V * (y[27] - y[28])) / atray,
                 (FL * (F28 - F29) - V * (y[28] - y[29])) / atray,
                 (FL * (F29 - F30) - V * (y[29] - y[30])) / atray,
                 (FL * (F30 - F31) - V * (y[30] - y[31])) / atray,
                 (FL * F31 - (Feed - D) * F32 - V * y[31]) / areb,
            }); ;
            };
        }
        #endregion
    }
}
