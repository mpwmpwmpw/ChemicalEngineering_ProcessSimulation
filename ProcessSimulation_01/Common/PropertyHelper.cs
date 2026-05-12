using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public static class PropertyHelper
    {
        /// <summary>
        /// 获取指定类型的指定列名的属性数组
        /// 作用类型：实体模型层的实体类
        /// 当cols为空时返回全部属性数组
        /// 希望返回部分数组时输入cols使用英文逗号隔开
        /// 支持大小写模糊输入
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cols"></param>
        /// <returns></returns>
        public static PropertyInfo[] GetTypeProperties<T>(string cols)
        {
            Type type = typeof(T);
            List<string> listCols = StringHelper.GetStrList(cols, ',');
            // 获取所有属性
            PropertyInfo[] properties = type.GetProperties();
            if (listCols != null && listCols.Count > 0)
            {
                properties = properties.Where(p => listCols.Contains(p.GetColName().ToLower())).ToArray();
            }
            return properties;
        }
    }
}
