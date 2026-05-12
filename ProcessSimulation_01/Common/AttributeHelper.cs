using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Common.CustomAttributes;

namespace Common
{
    public static class AttributeHelper
    {
        /// <summary>
        /// 获取映射表名
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string GetName(this Type type)
        {
            string tableName = string.Empty;
            object[] attrObjects = type.GetCustomAttributes(false);
            foreach (object attrObject in attrObjects)
            {
                if (attrObject is TableAttribute tableAttribute)
                {
                    tableName = tableAttribute.TableName;
                }
            }
            if (string.IsNullOrEmpty(tableName))
            {
                tableName = type.Name;
            }
            return tableName;
        }

        /// <summary>
        /// 获取映射列名
        /// </summary>
        /// <param name="propertyInfo"></param>
        /// <returns></returns>
        public static string GetColName(this PropertyInfo propertyInfo)
        {
            string columnName = string.Empty;
            object[] attrObjects = propertyInfo.GetCustomAttributes(false);
            foreach (object attr in attrObjects)
            {
                if (attr is ColumnAttribute columnAttribute)
                {
                    columnName = columnAttribute.ColumnName;
                }
            }
            if (string.IsNullOrEmpty(columnName))
            {
                columnName = propertyInfo.Name;
            }

            return columnName;
        }

        /// <summary>
        /// 获取主键名
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string GetPrimary(this Type type)
        {
            string primaryName = string.Empty;
            object[] attrObjects = type.GetCustomAttributes(false);
            foreach (object attrObject in attrObjects)
            {
                if (attrObject is PrimaryKeyAttribute primaryKeAttribute)
                {
                    primaryName = primaryKeAttribute.PrimaryKeyName;
                    return primaryName;
                }
            }
            return null;
        }

        /// <summary>
        /// 判断是否为主键
        /// </summary>
        /// <param name="type"></param>
        /// <param name="property"></param>
        /// <returns></returns>
        public static bool IsPrimary(this Type type, PropertyInfo property)
        {
            // 获取主键名
            string primaryKeyName = type.GetPrimary();
            // 获取指定属性的映射列名
            string columnName = property.GetColName();
            // 判断是否相等
            return primaryKeyName == columnName;
        }

        /// <summary>
        /// 判断主键是否自增长
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool IsIncrement(this Type type)
        {
            object[] attrObjects = type.GetCustomAttributes(false);
            foreach (object attrObject in attrObjects)
            {
                if (attrObject is PrimaryKeyAttribute primaryKeyAttribute)
                {
                    return primaryKeyAttribute.AutoIncrement;
                }
            }
            return false;
        }
    }
}
