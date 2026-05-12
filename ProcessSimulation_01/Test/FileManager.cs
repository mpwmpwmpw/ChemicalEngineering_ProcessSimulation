using Common;
using DiagramDemoModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace DiagramDemo.BLL
{
    public class FileManager : SingleInstance<FileManager>
    {
        private FileManager()
        {

        }
        #region 二进制存取
        #region 序列化

        //存储数据
        public bool SerializeDictionary(string filename, Dictionary<string, UnitsInfo> dictionary)
        {
            try
            {
                // 创建一个二进制格式化器
                BinaryFormatter formatter = new BinaryFormatter();
                // 开启一个文件流
                using (FileStream stream = new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    // 序列化对象并写入文件
                    formatter.Serialize(stream, dictionary);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion

        #region 反序列化
        public bool ReadDictionaryFromFile(string filename)
        {
            try
            {
                // 创建一个二进制格式化器
                BinaryFormatter formatter = new BinaryFormatter();
                // 打开文件流
                using (FileStream stream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    // 反序列化对象并返回
                    Dictionary<string, UnitsInfo> deserializedDictionary = (Dictionary<string, UnitsInfo>)formatter.Deserialize(stream);
                    // 打印反序列化后的字典内容
                    foreach (KeyValuePair<string, UnitsInfo> kvp in deserializedDictionary)
                    {
                        //MessageBox.Show("Key: {0}, Value: {1}" + kvp.Key + kvp.Value);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion
        #endregion

        #region JSON存取
        #region 序列化
        public void savetofile(string fileFullPath, Dictionary<string, UnitsInfo> myDictionary)
        {
            try
            {
                // 将字典序列化为JSON字符串
                string jsonString = JsonConvert.SerializeObject(myDictionary);
                // 将JSON字符串保存到文件
                File.WriteAllText(fileFullPath, jsonString);
            }
            catch (Exception ex)
            {
                return;
            }
        }
        #endregion
        #region 反序列化
        public void readfromfile(string fileFullPath)
        {
            try
            {
                // 从文件读取JSON字符串
                string jsonString = File.ReadAllText(fileFullPath);
                // 将JSON字符串反序列化为字典
                Dictionary<string, UnitsInfo> myDictionary = JsonConvert.DeserializeObject<Dictionary<string, UnitsInfo>>(jsonString);
                //内部数据清零
                ThermoPackageManager.Instance.FinalUnitsInfoDic.Clear();
                //关联字典清零
                ThermoPackageManager.Instance.NameToGuid.Clear();
                //内部数据赋值
                foreach (KeyValuePair<string, UnitsInfo> kvp in myDictionary)
                {
                    ThermoPackageManager.Instance.FinalUnitsInfoDic.Add(kvp.Key, kvp.Value);
                    //恢复关联数据
                    ThermoPackageManager.Instance.NameToGuid.Add(kvp.Value.Text, kvp.Key);
                }
            }
            catch (Exception ex)
            {
                return;
            }
        }
        #endregion
        #endregion
    }
}
