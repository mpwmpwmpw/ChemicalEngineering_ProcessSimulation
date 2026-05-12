using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Protobuf;
using Google.Protobuf.Collections;

namespace Common.ProgressControlProtobuf
{
    public static class ProtobufHelper
    {
        /// <summary>
        /// 序列化为bytes
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static byte[] Serialize<T>(T obj) where T : IMessage
        {
            return obj.ToByteArray();
        }

        /// <summary>
        /// 字符串反序列化对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <returns></returns>
        public static T Deserialize<T>(byte[] data) where T : class, IMessage, new()
        {
            T obj = new T();
            IMessage message = obj.Descriptor.Parser.ParseFrom(data);
            if(message is T t)
            {
                return t;
            }
            Common.Log.LogHelper.Error("ProtobufHelper : Deserialize Failed");
            return null;
        }

        /// <summary>
        /// 将字典中的每一项加入Map中
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="J"></typeparam>
        /// <param name="map"></param>
        /// <param name="dic"></param>
        public static void AddDicToMap<T, J>(MapField<T, J> map, Dictionary<T, J> dic)
        {
            if(dic == null || map == null)
            {
                return;
            }
            foreach(KeyValuePair<T, J> pair in dic)
            {
                map.Add(pair.Key, pair.Value);
            }
        }

        public static Dictionary<T, J> TurnMapToDic<T, J>(MapField<T, J> map)
        {
            if (map == null)
            {
                return null;
            }
            Dictionary < T, J > dic = new Dictionary < T, J >();
            foreach (var pair in map)
            {
                dic[pair.Key] = pair.Value;
            }
            return dic;
        }

        public static RepeatedField<T> TurnListToRepeatedField<T>(List<T> list)
        {
            if(list == null)
            {
                return null;
            }
            RepeatedField<T> repeatedField = new RepeatedField<T>();
            repeatedField.Add(list);
            return repeatedField;
        }

        public static List<T> TurnRepeatedFieldToList<T>(RepeatedField<T> repeatedField)
        {
            if (repeatedField == null)
            {
                return null;
            }
            List<T> list = new List<T>();
            foreach(T t in repeatedField)
            {
                list.Add(t);
            }
            return list;
        }
    }
}
