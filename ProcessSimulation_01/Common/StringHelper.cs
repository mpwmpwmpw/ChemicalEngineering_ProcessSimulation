using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    /// <summary>
    /// 字符串处理类
    /// </summary>
    public class StringHelper
    {
        /// <summary>
        /// 将字符串根据分隔符转换为lsit
        /// </summary>
        /// <param name="str">字符串</param>
        /// <param name="speater">字符串中的分隔符</param>
        /// <returns></returns>
        public static List<string> GetStrList(string str, char speater)
        {
            List<string> list = new List<string>();
            string[] ss = str.Split(speater);
            for (int i = 0; i < ss.Length; i++)
            {
                if (ss[i] != "")
                {
                    list.Add(ss[i]);
                }
            }
            return list;
        }

        /// <summary>
        /// 将一个字符串转按照分割符转换为数组
        /// </summary>
        /// <param name="str">字符串</param>
        /// <param name="speater">字符串中的分隔符</param>
        /// <returns></returns>
        public static string[] GetStrArray(string str, char speater)
        {
            List<string> list = new List<string>();
            string[] ss = str.Split(speater);
            for (int i = 0; i < ss.Length; i++)
            {
                if (ss[i] != "")
                {
                    list.Add(ss[i]);
                }
            }
            return list.ToArray();
        }

        /// <summary>
        /// 把 List 按照分隔符组装成 string
        /// </summary>
        /// <param name="strs">保存一窜字符串的集合</param>
        /// <param name="speater">分隔符</param>
        /// <returns></returns>
        public static string GetListStr(List<string> strs, char speater)
        {
            string str = "";
            for (int i = 0; i < strs.Count; i++)
            {
                if (i == strs.Count - 1)
                {
                    str += strs[i];
                }
                else
                {
                    str += strs[i];
                    str += strs[i] + speater;
                }
            }
            return str;
        }

        /// <summary>
        ///  把 List 按照分隔符得到数组列表以逗号分隔的字符串
        /// </summary>
        /// <param name="list">保存一窜字符串的集合</param>
        /// <returns></returns>
        public static string GetArrayStr(List<string> list)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < list.Count; i++)
            {
                if (i == list.Count - 1)
                {
                    sb.Append(list[i]);
                }
                else
                {
                    sb.Append(list[i]);
                    sb.Append(",");
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// 把 List 按照分隔符得到数组列表以逗号分隔的字符串
        /// </summary>
        /// <param name="list">保存一串int集合</param>
        /// <returns></returns>
        public static string GetArrayValueStr(Dictionary<int, int> list)
        {
            if (list.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                foreach (KeyValuePair<int, int> kvp in list)
                {
                    sb.Append(kvp.Value + ",");
                }
                return sb.ToString();
            }
            else
            {
                return "";
            }
        }

        /// <summary>
        /// 删除字符串最后结尾的一个逗号
        /// </summary>
        /// <param name="str">字符串</param>
        /// <returns></returns>
        public static string DelLastComma(string str)
        {
            return str.Substring(0, str.LastIndexOf(","));
        }

        /// <summary>
        /// 删除字符串最后结尾的指定字符后的字符
        /// </summary>
        /// <param name="str">字符串</param>
        /// <param name="strchar">字符</param>
        /// <returns></returns>
        public static string DelLastChar(string str, string strchar)
        {
            return str.Substring(0, str.LastIndexOf(strchar));
        }

        /// <summary>
        /// 将一个字符串转换成全角[百度全角和半角的含义]
        /// </summary>
        /// <param name="input">输入的字符串</param>
        /// <returns></returns>
        public static string ToSBC(string input)
        {
            //半角转全角：
            char[] c = input.ToCharArray();
            for (int i = 0; i < c.Length; i++)
            {
                if (c[i] == 32)
                {
                    c[i] = (char)12288;
                    continue;
                }
                if (c[i] < 127)
                    c[i] = (char)(c[i] + 65248);
            }
            return new string(c);
        }

        /// <summary>
        ///将一个字符串转换成半角
        /// </summary>
        /// <param name="input">输入的字符串</param>
        /// <returns></returns>
        public static string ToDBC(string input)
        {
            //转全角
            char[] c = input.ToCharArray();
            for (int i = 0; i < c.Length; i++)
            {
                if (c[i] == 12288)
                {
                    c[i] = (char)32;
                    continue;
                }
                if (c[i] > 65280 && c[i] < 65375)
                    c[i] = (char)(c[i] - 65248);
            }
            return new string(c);
        }

        /// <summary>
        /// 将一个字符串按照指定分隔符装成 List 去除重复
        /// </summary>
        /// <param name="o_str">字符串</param>
        /// <param name="sepeater">分隔符</param>
        /// <returns></returns>
        public static List<string> GetSubStringList(string o_str, char sepeater)
        {
            List<string> list = new List<string>();
            string[] ss = o_str.Split(sepeater);
            foreach (string s in ss)
            {
                if (!string.IsNullOrEmpty(s) && s != sepeater.ToString())
                {
                    list.Add(s);
                }
            }
            return list;
        }

        /// <summary>
        /// 截取指定长度字符串 
        /// </summary>
        /// <param name="str">字符串</param>
        /// <param name="index">下标</param>
        /// <param name="leg">长度</param>
        /// <returns></returns>
        public static int GetStrJie(string str, int index, int leg)
        {
            string s = str.Substring(index, leg);
            return s.Length;
        }

    }
}
