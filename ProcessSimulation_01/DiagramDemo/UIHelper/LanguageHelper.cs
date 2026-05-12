using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DiagramDemoModel;
using Common.ProgressControlProtobuf;

namespace DiagramDemo.UIHelper
{
    public static class LanguageHelper
    {
        static LanguageHelper()
        {
        }

        public static string GetNameByString(string str)
        {
            if (str == "" || !StringDictionary.ContainsKey(str))
            {
                return str;
            }
            return StringDictionary[str];
        }
        /// <summary>
        /// 字符串字典
        /// </summary>
        private static Dictionary<string, string> StringDictionary = new Dictionary<string, string>();

        private static void WriteToDic(string key, string value)
        {
            if(StringDictionary.ContainsKey(key))
            {
                Common.Log.LogHelper.Warnning("LanguageHelper Write To Dic Error， key is : " + key);
                return;
            }
            StringDictionary.Add(key, value);
        }
    }
}
