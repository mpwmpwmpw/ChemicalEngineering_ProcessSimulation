using System;
using System.Collections.Generic;
using System.Linq;
using NLua;
using System.Windows.Forms;
using SharpProp;
using UnitsNet.NumberExtensions.NumberToPressure;
using UnitsNet.NumberExtensions.NumberToTemperature;
using UnitsNet.NumberExtensions.NumberToRatio;
using DiagramDemoModel;
using MathNet.Numerics.OdeSolvers;
using MathNet.Symbolics;
using System.IO;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using DiagramDemo.BLL;

namespace DiagramDemo
{
    public partial class LuaModule : Form
    {
        public LuaModule(string Guid)
        {
            InitializeComponent();
            label_guid.Text = Guid; 
            this.guid = Guid;
        }
        public string guid = string.Empty;
        private void button1_Click(object sender, EventArgs e)
        {
            //存储代码
            YesOrNo();
        }
        private void LuaDefinedModule_Load(object sender, EventArgs e)
        {
            if (ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Extend.Date != null)
            {//更新存储文件
                richTextBox_Lua.Text = ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Extend.Date.ToString();
            }
            else 
            { 
                return; 
            }
        }
        #region 是否保存
        public void YesOrNo()
        {
            // 弹出对话框询问是否保存
            DialogResult result = MessageBox.Show
            (
                "是否保存代码？",
                "保存询问",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question
            );

            // 根据用户的选择执行不同的操作
            if (result == DialogResult.Yes)
            {
                // 用户选择了"Yes"，保存数据
                ThermoPackageManager.Instance.FinalUnitsInfoDic[guid].Extend.Date = richTextBox_Lua.Text;
            }
            else if (result == DialogResult.No)
            {
                // 用户选择了"No"，不保存，关闭窗口
                return;
            }
            else if (result == DialogResult.Cancel)
            {
                // 用户选择了"Cancel"，取消关闭窗口
                return;
            }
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
            public double[] PredictParameters(double a,double b)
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
