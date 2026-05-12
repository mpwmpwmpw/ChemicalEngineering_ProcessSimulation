using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class Matrix
    {
        // 构造函数
        public Matrix(int rowNum, int colNum)
        {
            _matrix = new double[rowNum, colNum];
        }
        public Matrix(double[,] matrix)
        {
            _matrix = matrix;
        }

        // 矩阵数据
        private double[ , ] _matrix;

        // 矩阵行列数
        public int RowNum
        {
            get
            {
                return _matrix.GetLength(0);
            }
        }
        private int ColNum
        {
            get
            {
                return _matrix.GetLength(1);
            }
        }

        // 矩阵元素索引
        public double GetMatrixValue(int rowIndex, int colIndex)
        {
            if (rowIndex < 0 || rowIndex > RowNum || colIndex < 0 || colIndex > ColNum)
            {
                throw new Exception("索引超出矩阵限制");
            }
            return _matrix[rowIndex, colIndex];
        }

        // 设置矩阵元素
        public void GetMatrixValue(int rowIndex, int colIndex, double value)
        {
            if (rowIndex < 0 || rowIndex > RowNum || colIndex < 0 || colIndex > ColNum)
            {
                throw new Exception("索引超出矩阵限制");
            }
            _matrix[rowIndex, colIndex] = value;
        }
    }
}
