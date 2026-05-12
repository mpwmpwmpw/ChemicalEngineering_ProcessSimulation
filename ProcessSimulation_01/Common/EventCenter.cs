using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgressControl.BLL
{
    public class EventCenter : SingleInstance<EventCenter>
    {
        private EventCenter()
        {

        }

        // 事件委托字典
        private Dictionary<string, List<Action<Object>>> eventsHandlerDic = new Dictionary<string, List<Action<Object>>>();

        // 向一个事件中增加委托
        public void AddListener(string eventName, Action<Object> action)
        {
            if (eventsHandlerDic == null)
            {
                return;
            }
            string eventLogStr = "event AddListener! EventName:" + eventName;
            Common.Log.LogHelper.Info(eventLogStr);
            // 如果存在事件名，则向事件中增加委托
            if (eventsHandlerDic.ContainsKey(eventName))
            {
                eventsHandlerDic[eventName].Add(action);
            }
            // 如果不存在事件名，创建List，并加入委托
            else
            {
                eventsHandlerDic[eventName] = new List<Action<Object>>();
                eventsHandlerDic[eventName].Add(action);
            }           
        }

        // 移除事件
        public void RemoveListener(string eventName, Action<Object> action)
        {
            if (eventsHandlerDic == null || !eventsHandlerDic.ContainsKey(eventName))
            {
                return;
            }
            string eventLogStr = "event RemoveListener! EventName:" + eventName;
            Common.Log.LogHelper.Info(eventLogStr);
            eventsHandlerDic[eventName].Remove(action);
            if (eventsHandlerDic[eventName].Count == 0)
            {
                eventsHandlerDic.Remove(eventName);
            }
        }

        // 执行委托
        public void Invoke(string eventName, Object ob = null)
        {
            if (!eventsHandlerDic.ContainsKey(eventName))
            {
                return;
            }
            string eventLogStr = "event Invoke! EventName:" + eventName;
            Common.Log.LogHelper.Info(eventLogStr);
            // 执行委托列表
            foreach (Action<object> action in eventsHandlerDic[eventName])
            {
                action.Invoke(ob);
            } 
        }

        // 修改事件中的某项委托
        public void ModifyHandlerInListener(string eventName, Action<Object> newAction, Action<Object> oldAction)
        {
            if (eventsHandlerDic == null || !eventsHandlerDic.ContainsKey(eventName))
            {
                return;
            }

            for (int i=0; i< eventsHandlerDic[eventName].Count; i++)
            {
                if(oldAction == eventsHandlerDic[eventName][i])
                {
                    eventsHandlerDic[eventName][i] = newAction;
                }
            }
        }
    }
}
