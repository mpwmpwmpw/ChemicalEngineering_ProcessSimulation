using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Common;
using EnumsNET;

namespace DiagramDemo.UIHelper
{
    public static class EnumConvertHelper
    {
        /// <summary>
        /// 绑定ComboBoxEx数据源到枚举类型(翻译后)
        /// </summary>
        /// <param name="comboBox"></param>
        /// <param name="enumType"></param>
        /// <param name="selectIndex"></param>
        public static void BindToEnumNameWithTranslate(this ComboBox comboBox, Type enumType, int selectIndex = 0)
        {
            Dictionary<int, string> enumDic = EnumHelper.EnumToDictionary(enumType, e => e.GetDescription());
            if (enumDic == null || enumDic.Count == 0)
            {
                return;
            }
            List<ComboxBindingResource> bindingResourcesList = new List<ComboxBindingResource>();
            foreach (var pair in enumDic)
            {
                bindingResourcesList.Add(new ComboxBindingResource(pair.Key, pair.Value, LanguageHelper.GetNameByString(pair.Value)));
            }
            comboBox.DataSource = bindingResourcesList;
            comboBox.ValueMember = nameof(ComboxBindingResource.Name);
            comboBox.DisplayMember = nameof(ComboxBindingResource.Description);
            comboBox.SelectedIndex = selectIndex;
        }
        /// <summary>
        /// 绑定ComboBoxEx数据源到枚举类型
        /// </summary>
        /// <param name="cmb"></param>
        /// <param name="enumType"></param>
        /// <param name="selectIndex"></param>
        public static void BindToEnumName(this ComboBox cmb, Type enumType, int selectIndex = 0)
        {
            cmb.DataSource = Enum.GetNames(enumType);
        }

        /// <summary>
        ///  获取选择项
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cmb"></param>
        /// <returns></returns>
        public static T GetSelectedItemToEnum<T>(this ComboBox cmb)
        {
            return (T)Enum.Parse(typeof(T), cmb.SelectedItem.ToString(), false);
        }

        /// <summary>
        /// 设置选定项
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cmb"></param>
        /// <param name="t"></param>
        public static void SetSelectedItemToEnum<T>(this ComboBox cmb, T t)
        {
            cmb.SelectedItem = t.ToString();
        }
    }

    /// <summary>
    /// Combox的绑定类
    /// </summary>
    public class ComboxBindingResource
    {
        public ComboxBindingResource(int id, string name, string description)
        {
            ID = id;
            Name = name;
            Description = description;
        }
        public int ID { get; private set; } = 0;
        public string Name { get; private set; } = String.Empty;
        public string Description { get; private set; } = String.Empty;
    }
}
