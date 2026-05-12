using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramDemo.BLL
{
    public class ExcelSave
    {
        #region Excel文件存储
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
                for (int j = 0; j < Num[i].Length; j++)
                {
                    ICell cell = row.CreateCell(j);
                    cell.SetCellValue(Num[i][j]);
                }
            }
            // 保存工作簿到文件
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filePath = Path.Combine(desktopPath, "二元精馏降阶非线性模型数据.xlsx");
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(fs);
            }
        }
        public void SaveExcel(double[][] Num, double[][] Num1)
        {
            // 创建工作簿对象
            IWorkbook workbook = new XSSFWorkbook();

            // 创建工作表对象
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            // 将数据写入 Excel 工作表
            for (int i = 0; i < 2; i++)
            {
                IRow row = worksheet.CreateRow(i);
                for (int j = 0; j < 30; j++)
                {
                    ICell cell = row.CreateCell(j);
                    cell.SetCellValue(Num[i][j * 2]);
                }
                for (int j = 30; j < 61; j++)
                {
                    ICell cell = row.CreateCell(j);
                    cell.SetCellValue(Num1[i][(j - 30) * 2]);
                }
            }
            // 保存工作簿到文件
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filePath = Path.Combine(desktopPath, "CSTR模型数据.xlsx");
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(fs);
            }
        }
        #endregion
        #region Excel文件读取
        public double[][] ReadExcel(string filePath)
        {
            // 创建一个二维数组用于保存数据
            double[][] data = new double[2][];
            double[] num = new double[61];
            // 使用FileStream打开Excel文件
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            using (FileStream file = new FileStream(Path.Combine(desktopPath, filePath), FileMode.Open, FileAccess.Read))
            {
                // 创建一个工作簿对象
                XSSFWorkbook workbook = new XSSFWorkbook(file);

                // 获取第一个工作表
                ISheet sheet = workbook.GetSheetAt(0);

                // 获取行数和列数
                int rowCount = sheet.LastRowNum + 1;
                int columnCount = sheet.GetRow(0).LastCellNum;

                // 依次读取每个单元格的值并保存到二维数组中
                for (int i = 0; i < 2; i++)
                {
                    IRow row = sheet.GetRow(i);
                    for (int j = 0; j < columnCount; j++)
                    {
                        ICell cell = row.GetCell(j);
                        if (cell != null && cell.CellType == CellType.Numeric)
                        {
                            num[j] = cell.NumericCellValue;
                        }
                    }
                    data[i] = num;
                }
            }
            return data;
        }
        #endregion
    }
}
