using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathNet.Numerics.OdeSolvers;

namespace DiagramDemo.BLL
{
    public class Six_lumpedModel
    {
        #region 重油催化裂化六集总模型使用含参数(结合龙格库塔法)的粒子群算法计算微分方程参数最优解
        public double[] PredictParameters()
        {
            // 执行长时间的计算操作
            PSO pso = new PSO(swarmSize: 100, maxIterations: 300, FunctionTolerance: 0.03, positionRange: new double[] { 721.5826701, 739.3401364, 362.752419, 77.17715127, 14.42191351, 186.9482018, 5.147248704, 7.846330089, 25, 75.36249574, 12.90745065, 25, 4.810491577, 2.434439551, 1500.637783, 1232.233561, 604.587365, 128.6285854, 24.03652252, 311.5803364, 8.57874784, 13.07721682, 150, 125.6041596, 21.51241775, 150, 8.017485962, 4.057399252 }, // 参数范围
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
        #region 重油催化裂化模拟结果的误差求解
        public double[] error()
        {
            double[] result = new double[] { 1336.74, 1013.97, 440.71, 104.91, 17.48, 247.38, 7.49, 10.00, 45.13, 99.98, 16.79, 52.74, 7.96, 3.52 };
            //double[] result = new double[] { 1389.925, 1000.385, 405.75, 90.05, 22.3722, 200.3919, 7.7989, 8.7549, 73.4569, 110.9955, 15.9836, 135.3475, 7.5331, 4.0267 };
            RungeKuttafunction(result, 535, 246, 10.60, 1.17);
            //误差求解
            double[] T = { 535.00, 535.00, 535.00, 535.00, 535.00 };
            double[] P = { 249.43, 250.29, 251.14, 255.43, 252.00 };
            double[] Rco = { 8.23, 8.22, 8.30, 8.33, 8.11 };
            double[] Tc = { 1.50, 1.50, 1.47, 1.48, 1.54 };
            double[] T1 = { 0.1927, 0.1955, 0.1777, 0.1719, 0.2169 };
            double[] T2 = { 0.2219, 0.2221, 0.2200, 0.2182, 0.2246 };
            double[] T3 = { 0.3140, 0.3129, 0.3207, 0.3239, 0.3032 };
            double[] T4 = { 0.1916, 0.1906, 0.1973, 0.2003, 0.1826 };
            double[] T5 = { 0.0413, 0.0411, 0.0425, 0.0431, 0.0395 };
            double RSMD1 = 0;
            double RSMD2 = 0;
            double RSMD3 = 0;
            double RSMD4 = 0;
            double RSMD5 = 0;
            double RSMD6 = 0;
            for (int i = 0; i < 5; i++)
            {
                double[] D = RungeKuttafunction(result, T[i], P[i], Rco[i], Tc[i]);
                //重油误差
                RSMD1 = Math.Abs(D[0] - T1[i]) / T1[i] + RSMD1;
                //柴油误差
                RSMD2 = Math.Abs(D[1] - T2[i]) / T2[i] + RSMD2;
                // 汽油误差
                RSMD3 = Math.Abs(D[2] - T3[i]) / T3[i] + RSMD3;
                //天然气误差
                RSMD4 = Math.Abs(D[3] - T4[i]) / T4[i] + RSMD4;
                //干气误差
                RSMD5 = Math.Abs(D[4] - T5[i]) / T5[i] + RSMD5;
                //焦炭误差
                RSMD6 = Math.Abs(D[5] - (1 - T1[i] - T2[i] - T3[i] - T4[i] - T5[i])) / (1 - T1[i] - T2[i] - T3[i] - T4[i] - T5[i]) + RSMD6;
            }
            double[] error = new double[6];
            error[0] = RSMD1 / 5;
            error[1] = RSMD2 / 5;
            error[2] = RSMD3 / 5;
            error[3] = RSMD4 / 5;
            error[4] = RSMD5 / 5;
            error[5] = RSMD6 / 5;
            return error;
        }
        #endregion
    }
}
