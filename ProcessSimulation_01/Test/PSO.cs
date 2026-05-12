using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramDemo.BLL
{
    //粒子群算法
    public class PSO
    {
        private int dimension; //参数个数
        private int swarmSize; // 粒子群规模
        private double functionTolerance; // 函数容差
        double previousGlobalBestFitness;
        private int maxIterations; // 最大迭代次数
        private double[] positionRange; // 参数范围，如果有n个参数，则参数反应数组中应该有2*n个数值，用于限定范围。
        private double inertiaWeight; // 惯性权重
        private double cognitiveWeight; // 认知权重
        private double socialWeight; // 社会权重
        public PSO(int swarmSize, int maxIterations, double FunctionTolerance, double[] positionRange,
            double inertiaWeight, double cognitiveWeight, double socialWeight)
        {
            this.swarmSize = swarmSize;
            this.maxIterations = maxIterations;
            dimension = positionRange.Length / 2;
            functionTolerance = FunctionTolerance;
            this.positionRange = positionRange;
            this.inertiaWeight = inertiaWeight;
            this.cognitiveWeight = cognitiveWeight;
            this.socialWeight = socialWeight;
        }
        private bool IsFunctionToleranceMet(double globalBestFitness)
        {
            // 判断当前全局最优适应度值与上一轮迭代时的全局最优适应度值的差是否小于等于函数容差值
            return Math.Abs(globalBestFitness - previousGlobalBestFitness) <= functionTolerance;
        }
        public double[] Solve(Func<double[], double> objectiveFunction)
        {
            double[][] positions = new double[swarmSize][];
            double[][] velocities = new double[swarmSize][];
            double[] bestPositions = new double[swarmSize];
            double globalBestFitness = double.MaxValue;
            previousGlobalBestFitness = globalBestFitness;
            double[] globalBestPosition = new double[dimension];

            // 初始化粒子群位置和速度
            Random random = new Random();
            for (int i = 0; i < swarmSize; i++)
            {
                positions[i] = new double[dimension];
                velocities[i] = new double[dimension];
                for (int j = 0; j < dimension; j++)
                {
                    positions[i][j] = random.NextDouble() * (positionRange[j] - positionRange[j + dimension]) + positionRange[j + dimension];
                    velocities[i][j] = random.NextDouble() * (positionRange[j] - positionRange[j + dimension]);
                }
                bestPositions[i] = double.MaxValue;
            }
            // 执行长时间的操作
            // 迭代寻找最优解
            for (int iteration = 0; iteration < maxIterations; iteration++)
            {
                for (int i = 0; i < swarmSize; i++)
                {
                    double fitness = objectiveFunction(positions[i]);
                    if (fitness < globalBestFitness)
                    {
                        previousGlobalBestFitness = globalBestFitness;
                        globalBestFitness = fitness;
                        positions[i].CopyTo(globalBestPosition, 0);
                    }
                }
                // 判断是否达到函数容差的要求
                if (IsFunctionToleranceMet(globalBestFitness))
                {
                    break; // 停止算法迭代
                }
                for (int i = 0; i < swarmSize; i++)
                {
                    for (int j = 0; j < dimension; j++)
                    {
                        velocities[i][j] = inertiaWeight * velocities[i][j]
                            + cognitiveWeight * random.NextDouble() * (bestPositions[j] - positions[i][j])
                            + socialWeight * random.NextDouble() * (globalBestPosition[j] - positions[i][j]);

                        positions[i][j] += velocities[i][j];
                        // 限制粒子位置在参数范围内
                        if (positions[i][j] > positionRange[j + dimension])
                            positions[i][j] = positionRange[j + dimension];
                        else if (positions[i][j] < positionRange[j])
                            positions[i][j] = positionRange[j];
                    }
                }
            }
            return globalBestPosition;
        }
    }
}
