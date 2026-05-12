using DiagramDemoModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Timers;
using OPCAutomation;
using Common;

namespace DiagramDemo.BLL
{
    public class OPCManager : SingleInstance<OPCManager>
    {
        //定义字典，值为对应的属性和OPCServer类
        public Dictionary<string, OPCServerInfo> OPCAttributeDic { get; set; } = new Dictionary<string, OPCServerInfo>();
        //定义临时存储OPC服务器和IP对应的字典
        public Dictionary<string, string> OPCServerIPDic { get; set; } = new Dictionary<string, string>();
        public List<OPCModel> OPCList { get; set; } = new List<OPCModel>();
        //记录当前OPC连接状态
        int num;
        //尝试重连的次数
        public int TryReLinkNum;
        //定时器
        private static Timer aTimer;
        private OPCManager()
        {
        }
        private OPCServer _opcServer;
        private string _IPAddress;
        //页面实时读取的数据数组
        private Array _serverHandle;
        #region 初始化OPCServer对象
        public void Init()
        {
            _opcServer = new OPCServer();
        }
        //页面加载时将数据更改
        public void Init(string ipname)
        {
            _opcServer = OPCAttributeDic[ipname].opcServer;
        }
        /// <summary>
        /// 获取字典中的Server对象
        /// </summary>
        /// <param name="IP"></param>
        /// <returns></returns>
        public OPCServer GetOPCServer(string ipName)
        {
            if (OPCAttributeDic.ContainsKey(ipName))
            {
                return OPCAttributeDic[ipName].opcServer;
            }
            return null;
        }
        #endregion
        #region 定时器设置
        public static void timer_Tick()
        {
            aTimer = new Timer(1000);
            aTimer.AutoReset = true;
            aTimer.Enabled = true;
            aTimer.Elapsed += new ElapsedEventHandler(DoTask);
        }
        public static void DoTask(object sender, EventArgs e)
        {
            if (Instance.OPCAttributeDic.Count > 0)
            {
                foreach (string item in Instance.OPCAttributeDic.Keys)
                {
                    if (Instance.OPCAttributeDic[item].OPCList.Count > 0)
                    {
                        Instance.GETOPCList(item, Instance.OPCAttributeDic[item].OPCList.Count);
                    }
                }
            }
        }
        #endregion
        #region 取得连接
        /// <summary>
        /// 获取当前IP下的Server对象数组
        /// </summary>
        /// <param name="IP"></param>
        /// <returns></returns>
        public object ConnectIP(string IP)
        {
            object serverlist = _opcServer.GetOPCServers(IP);
            _IPAddress = IP;
            return serverlist;
        }


        /// <summary>
        /// 将当前IP与服务器相连
        /// </summary>
        /// <param name="opcBrower"></param>
        public void ConnectServer(string ipname, string opcBrower)
        {
            try
            {
                _opcServer.Connect(opcBrower, null);
            }
            catch (Exception err)
            {

            }
            if (_opcServer.ServerState != (int)OPCServerState.OPCRunning)
                return;
            if (OPCAttributeDic.ContainsKey(ipname))
            {
            }
            else
            {
                OPCServerInfo opcinfo = new OPCServerInfo();
                OPCAttributeDic.Add(ipname, opcinfo);
            }
            OPCAttributeDic[ipname].opcServer = _opcServer;
            OPCAttributeDic[ipname].SetopcGroup();
            OPCServerIPDic.Add(ipname, opcBrower);
        }
        /// <summary>
        /// 获取当前服务器下的枝结点
        /// </summary>
        /// <param name="opcserver"></param>
        /// <returns></returns>
        public List<string> GetOPCBrower(string ipname)
        {
            if (OPCAttributeDic[ipname].opcServer == null)
                return null;
            List<string> BrowerList = new List<string>();
            OPCAttributeDic[ipname].SetBrower();
            OPCAttributeDic[ipname].Brower.ShowBranches();
            foreach (var it in OPCAttributeDic[ipname].Brower)
            {
                BrowerList.Add(it.ToString());
            }
            return BrowerList;
        }
        /// <summary>
        /// 获取枝结点下的叶结点
        /// </summary>
        /// <param name="branch"></param>
        /// <returns></returns>
        public List<string> GetOPCLeave(string ipname)
        {
            if (ipname == string.Empty)
                return null;
            List<string> LeaveList = new List<string>();
            OPCAttributeDic[ipname].Brower.MoveToRoot();
            try
            {
                OPCAttributeDic[ipname].Brower.ShowLeafs(true);
            }
            catch
            {
            }
            foreach (var it in OPCAttributeDic[ipname].Brower)
            {
                LeaveList.Add(it.ToString());
            }
            return LeaveList;
        }
        /// <summary>
        /// 获取枝结点下的末尾结点
        /// </summary>
        /// <param name="branch"></param>
        /// <returns></returns>
        public List<string> GetOPCLeaveDown(string ipname, string branch)
        {
            if (branch == null || ipname == string.Empty)
                return null;
            List<string> LeaveList = new List<string>();
            try
            {
                OPCAttributeDic[ipname].Brower.MoveDown(branch);
                OPCAttributeDic[ipname].Brower.ShowBranches();
            }
            catch
            {
            }
            foreach (var it in OPCAttributeDic[ipname].Brower)
            {
                LeaveList.Add(it.ToString());
            }
            return LeaveList;
        }
        /// <summary>
        /// 设置当前IP下的信号获取方式
        /// </summary>
        /// <param name="ipname"></param>
        /// <param name="selectedIndex"></param>
        public void SetKepserverGrop(string ipname, int selectedIndex)
        {
            if (OPCAttributeDic[ipname].ItemNum == 0)
                return;
            OPCAttributeDic[ipname].opcServer.OPCGroups.DefaultGroupIsActive = true;
            OPCAttributeDic[ipname].opcServer.OPCGroups.DefaultGroupDeadband = 0;
            //更新率（单位毫秒）
            OPCAttributeDic[ipname].opcGroup.UpdateRate = 500;
            OPCAttributeDic[ipname].opcGroup.IsActive = true;
            OPCAttributeDic[ipname].ProgressMode = selectedIndex;
            switch (selectedIndex)
            {
                case 0:
                    OPCAttributeDic[ipname].opcGroup.IsSubscribed = false;
                    break;
                case 1:
                    OPCAttributeDic[ipname].opcGroup.IsSubscribed = true;
                    break;
                case 2:
                    OPCAttributeDic[ipname].opcGroup.IsSubscribed = true;
                    break;
                default:
                    OPCAttributeDic[ipname].opcGroup.IsSubscribed = false;
                    break;
            }
        }
        #endregion
        #region 读取操作
        /// <summary>
        /// 读取选中的叶节点的数据
        /// </summary>
        /// <param name="ipname"></param>
        /// <param name="items"></param>
        /// <param name="selectedIndex"></param>
        /// <returns></returns>
        public List<OPCModel> Read(string ipname, IList items, int selectedIndex)
        {
            try
            {
                if (ipname == null || items.Count == 0 || selectedIndex == -1)
                    return null;
                SetKepserverGrop(ipname, selectedIndex);
                Array errors;
                if (OPCAttributeDic[ipname].ItemNum != 0 & OPCAttributeDic[ipname].opcGroup.OPCItems.Count != 0)
                {
                    OPCAttributeDic[ipname].opcGroup.OPCItems.Remove(OPCAttributeDic[ipname].ItemNum, OPCAttributeDic[ipname].serverHandle, out errors);
                }
                OPCAttributeDic[ipname].ItemNum = items.Count;
                OPCAttributeDic[ipname].SetopcItems();
                List<int> clientid = new List<int>();
                OPCAttributeDic[ipname].ItemList.Add("0");
                clientid.Add(0);
                AddlistView(ipname, items);
                for (int i = 0; i < OPCAttributeDic[ipname].ItemNum; i++)
                {
                    OPCAttributeDic[ipname].ItemList.Add(items[i].ToString());
                    clientid.Add(i + 1);
                }
                Array Itemid = OPCAttributeDic[ipname].ItemList.ToArray();
                Array Clientid = clientid.ToArray();
                Array values;
                object quality;
                object timestamp;
                int can;
                OPCAttributeDic[ipname].opcItems.AddItems(OPCAttributeDic[ipname].ItemNum, ref Itemid, ref Clientid, out _serverHandle, out errors);
                OPCAttributeDic[ipname].serverHandle = _serverHandle;

                switch (selectedIndex)
                {
                    case 0:
                        OPCAttributeDic[ipname].opcGroup.SyncRead((short)OPCDataSource.OPCDevice, OPCAttributeDic[ipname].ItemNum, ref _serverHandle, out values, out errors, out quality, out timestamp);
                        try
                        {
                            Kepgrop_SyncRead(OPCAttributeDic[ipname].ItemNum, ref Clientid, (Array)quality, ref values, (Array)timestamp);
                        }
                        catch (Exception ex)
                        {

                        }
                        break;
                    case 1:
                        OPCAttributeDic[ipname].opcGroup.DataChange -= Kepgrop_DataChange;
                        try
                        {
                            OPCAttributeDic[ipname].opcGroup.AsyncRead(_serverHandle.Length, ref _serverHandle, out errors, 999, out can);
                        }
                        catch (Exception ex)
                        {
                        }
                        OPCAttributeDic[ipname].opcGroup.AsyncReadComplete += Kepgrop_AsyncReadComplete;
                        break;
                    case 2:
                        OPCAttributeDic[ipname].opcGroup.DataChange += Kepgrop_DataChange;
                        break;
                }
                OPCAttributeDic[ipname].ItemList.Clear();
                return OPCAttributeDic[ipname].OPCList;
            }
            catch (Exception err)
            {
                return null;
            }
        }
        /// <summary>
        /// 将数据添加到字典和临时数组中
        /// </summary>
        /// <param name="ipname"></param>
        /// <param name="items"></param>
        private void AddlistView(string ipname, IList items)
        {
            OPCAttributeDic[ipname].OPCList.Clear();
            OPCList.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                OPCModel ll = new OPCModel();
                ll.Name = items[i].ToString();
                ll.Quality = "Bad";
                ll.Time = "0";
                ll.Position = i;
                OPCList.Add(ll);
                OPCAttributeDic[ipname].OPCList.Add(ll);
            }
        }
        /// <summary>
        /// 订阅导致的触发事件
        /// </summary>
        /// <param name="transactionID"></param>
        /// <param name="numitems"></param>
        /// <param name="clientHandles"></param>
        /// <param name="itemValues"></param>
        /// <param name="qualities"></param>
        /// <param name="timeStamps"></param>
        public void Kepgrop_DataChange(int transactionID, int numitems, ref Array clientHandles, ref Array itemValues, ref Array qualities, ref Array timeStamps)
        {
            try
            {
                for (int i = 1; i <= numitems; i++)
                {

                    try
                    {
                        if (itemValues.GetValue(i) == null)
                        {
                            OPCList[Convert.ToInt32(clientHandles.GetValue(i).ToString()) - 1].Value = "null";
                        }
                        else
                        {
                            OPCList[Convert.ToInt32(clientHandles.GetValue(i).ToString()) - 1].Value = itemValues.GetValue(i).ToString();
                        }
                        if (qualities.GetValue(i).ToString() == "192")
                        {
                            OPCList[Convert.ToInt32(clientHandles.GetValue(i).ToString()) - 1].Quality = "Good";
                        }
                        else
                        {
                            OPCList[Convert.ToInt32(clientHandles.GetValue(i).ToString()) - 1].Quality = "Bad";
                        }
                        // OPCList[Convert.ToInt32(clientHandles.GetValue(i).ToString()) - 1].Quality = qualities.GetValue(i).ToString();
                    }
                    catch
                    {
                    }
                }
            }
            catch (Exception err)
            {
            }
        }

        /// <summary>
        /// 异步读取函数触发的响应事件
        /// </summary>
        /// <param name="transactionID"></param>
        /// <param name="numItems"></param>
        /// <param name="clientHandles"></param>
        /// <param name="itemValues"></param>
        /// <param name="qualities"></param>
        /// <param name="timeStamps"></param>
        /// <param name="errors"></param>
        private void Kepgrop_AsyncReadComplete(int transactionID, int numItems, ref Array clientHandles, ref Array itemValues, ref Array qualities, ref Array timeStamps, ref Array errors)
        {
            try
            {
                for (int i = 1; i <= numItems; i++)
                {
                    OPCList[Convert.ToInt32(clientHandles.GetValue(i).ToString()) - 1].Value = itemValues.GetValue(i).ToString();

                    if (qualities.GetValue(i).ToString() == "192")
                    {
                        OPCList[Convert.ToInt32(clientHandles.GetValue(i).ToString()) - 1].Quality = "Good";
                    }
                    else
                    {
                        OPCList[Convert.ToInt32(clientHandles.GetValue(i).ToString()) - 1].Quality = "Bad";
                    }
                }
            }
            catch (Exception err)
            {

            }
        }
        /// <summary>
        /// 同步读取数据函数
        /// </summary>
        /// <param name="NumItems"></param>
        /// <param name="ClientHandles"></param>
        /// <param name="Qualities"></param>
        /// <param name="ItemValues"></param>
        /// <param name="TimeStamps"></param>
        private void Kepgrop_SyncRead(int NumItems, ref Array ClientHandles, Array Qualities, ref Array ItemValues, Array TimeStamps)
        {
            try
            {
                for (int i = 1; i <= NumItems; i++)
                {
                    OPCList[Convert.ToInt32(ClientHandles.GetValue(i).ToString()) - 1].Value = ItemValues.GetValue(i).ToString();
                    if (Qualities.GetValue(i).ToString() == "192")
                    {
                        OPCList[Convert.ToInt32(ClientHandles.GetValue(i).ToString()) - 1].Quality = "Good";
                    }
                    else
                    {
                        OPCList[Convert.ToInt32(ClientHandles.GetValue(i).ToString()) - 1].Quality = "Bad";
                    }
                }
            }
            catch (Exception err)
            {

            }
        }
        /// <summary>
        /// 判断leave树叶是否属于当前OPCServer下的叶节点。
        /// </summary>
        /// <param name="leave"></param>
        /// <returns></returns>
        public bool IsContainLeave(string ipname, string leave)
        {
            if (GetOPCLeave(ipname).Contains(leave))
                return true;
            return false;
        }
        public bool IsCorrectFormat(string ipname, string leave)
        {
            if (leave.Contains(".") & leave != OPCAttributeDic[ipname].opcServer.ServerName)
                return true;
            return false;
        }
        #endregion
        #region 将对应服务器下的数据写入对应字典中的信号数组中
        /// <summary>
        /// 获取ipname下的OPCServer类中的OPC信号
        /// </summary>
        /// <param name="ipname"></param>
        /// <param name="num"></param>

        public void GETOPCList(string ipname, int num)
        {
            for (int i = 1; i <= num; i++)
            {
                if (GETOPCValue(ipname, i) == null)
                    break;
                OPCAttributeDic[ipname].OPCList[i - 1].Value = GETOPCValue(ipname, i);
                OPCAttributeDic[ipname].OPCList[i - 1].Quality = GETOPCQulity(ipname, i);
            }
        }
        /// <summary>
        /// 获取ipname下的OPCServer类中的OPC信号数值
        /// </summary>
        /// <param name="ipname"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public string GETOPCValue(string ipname, int index)
        {
            try
            {
                if (OPCAttributeDic[ipname].serverHandle == null)
                    return null;
                int serverhandle = Convert.ToInt32(OPCAttributeDic[ipname].serverHandle.GetValue(index));
                if (OPCAttributeDic[ipname].opcItems.GetOPCItem(serverhandle).Value == null)
                    return null;
                string item = OPCAttributeDic[ipname].opcItems.GetOPCItem(serverhandle).Value.ToString();
                return item;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        /// <summary>
        /// 获取ipname下的OPCServer类中的OPC信号质量
        /// </summary>
        /// <param name="ipname"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public string GETOPCQulity(string ipname, int index)
        {
            try
            {
                int serverhandle = Convert.ToInt32(OPCAttributeDic[ipname].serverHandle.GetValue(index));
                string item = OPCAttributeDic[ipname].opcItems.GetOPCItem(serverhandle).Quality.ToString();
                return item;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        #endregion
        #region 写入操作
        /// <summary>
        /// 向字典中的服务器中写入数据
        /// </summary>
        /// <param name="ipname"></param>
        /// <param name="text"></param>
        /// <param name="selectindex"></param>
        public void WriteToServer(string ipname, string text, int selectindex)
        {
            if (OPCAttributeDic[ipname].ProgressMode != 2)
                return;
            Array error;
            List<int> itm = new List<int>();
            List<int> it = new List<int>();
            object[] valueTemp = new object[2];
            valueTemp[0] = "";
            valueTemp[1] = text;
            Array values = valueTemp;
            itm.Add(0);
            foreach (var v in OPCAttributeDic[ipname].serverHandle)
            {
                it.Add(Convert.ToInt32(v));
            };
            itm.Add(it[selectindex]);
            Array ss = itm.ToArray();
            OPCAttributeDic[ipname].opcGroup.AsyncWrite(1, ref ss, ref values, out error, 2009, out _);
        }
        public void WriteByOPCName(string ipname, double value, string OPCName)
        {
            string strValue = value.ToString();
            int index = 0;
            for (int i = 0; i < OPCAttributeDic[ipname].OPCList.Count; i++)
            {
                if (OPCAttributeDic[ipname].OPCList[i].Name == OPCName)
                {
                    index = i;
                    break;
                }
            }
            WriteToServer(ipname, strValue, index);
        }
        #endregion
        #region 断开连接
        /// <summary>
        /// 断开与OPC的连接
        /// </summary>
        /// <param name="ipname"></param>
        /// <returns></returns>
        public bool DisConnected(string ipname)
        {
            if (GetOPCServer(ipname).ServerState != (int)OPCServerState.OPCRunning)
            {
                return false;
            }
            try
            {
                OPCAttributeDic[ipname].opcGroup.DataChange -= Kepgrop_DataChange;

            }
            catch
            {
                GC.Collect();
            }

            try
            {
                OPCAttributeDic[ipname].opcServer.Disconnect();
                OPCAttributeDic.Remove(ipname);
            }
            catch
            {

                try
                {
                    GC.Collect();
                    OPCAttributeDic[ipname].opcServer.Disconnect();
                    OPCAttributeDic.Remove(ipname);
                }
                catch
                {
                    GC.Collect();
                }
            }
            return true;
        }
        #endregion
        #region 获取OPC数值的各个方法
        public double GetOPCValue(string ipname, int position)
        {
            if (position < 0 || position >= OPCAttributeDic[ipname].OPCList.Count)
            {
                return 0;
            }
            return double.Parse(OPCAttributeDic[ipname].OPCList[position].Value);
        }

        public double GetOPCValue(string ipname, string opcName)
        {
            foreach (OPCModel opcModel in OPCAttributeDic[ipname].OPCList)
            {
                if (opcModel.Name == opcName)
                {
                    return double.Parse(opcModel.Value);
                }
            }
            return 0;
        }
        public List<string> GetAllOPCIPs()
        {
            List<string> opcIPs = new List<string>();
            foreach (string item in OPCAttributeDic.Keys)
            {
                opcIPs.Add(item);
            }
            return opcIPs;
        }
        public List<string> GetAllOPCNames(string ipname)
        {
            List<string> opcNames = new List<string>();
            if (!OPCAttributeDic.ContainsKey(ipname))
            {
                return opcNames;
            }
            foreach (OPCModel opcModel in OPCAttributeDic[ipname].OPCList)
            {
                opcNames.Add(opcModel.Name);
            }
            return opcNames;
        }
        #endregion
        #region 检测断线并重连OPC服务 可以强制启动OPC服务程序
        /// <summary>
        /// 启动检测并尝试重连
        /// </summary>
        public void StartCheckAndTryReLink(string ipName, string serverName)
        {
            _IPAddress = ipName;
            WaitCheckAndTryDisConnectCallBack(serverName);
            if (!OPCAttributeDic.ContainsKey(ipName) & OPCServerIPDic.ContainsKey(ipName))
            {
                WaitCheckAndTryReLinkCallBack(ipName, serverName);
            }
        }
        /// <summary>
        /// 等待检测并尝试重连回调函数
        /// </summary>
        private void WaitCheckAndTryReLinkCallBack(string ipnName, string serverName)
        {
            //检测断线并重连
            try
            {
                Init();
                TryReLinkNum++;
                ConnectServer(ipnName, serverName);
            }
            catch
            {
            }
        }
        /// <summary>
        /// 等待断开
        /// </summary>
        private void WaitCheckAndTryDisConnectCallBack(string serverName)
        {
            //检测断线并重连
            try
            {
                num = OPCAttributeDic[_IPAddress].opcServer.ServerState;
                if (!OPCAttributeDic.ContainsKey(_IPAddress) || OPCAttributeDic[_IPAddress].opcServer == null)
                    return;
                else if (num != (int)OPCServerState.OPCRunning)
                {
                    #region 尝试重连
                    OPCAttributeDic[_IPAddress].opcServer.Disconnect();
                    OPCAttributeDic.Remove(_IPAddress);
                    #endregion
                }
            }
            catch
            {
            }
        }
        #endregion
        #region  PB存储和读取
        /// <summary>
        /// 将信号字典转换为PB并返回
        /// </summary>
        /// <returns></returns>
        //public Dictionary<string, PBOPCServerInfo> GetPBOPCServerInfo()
        //{
        //    PBOPCServerInfo data = new PBOPCServerInfo();
        //    Dictionary<string, PBOPCServerInfo> result = new Dictionary<string, PBOPCServerInfo>();
        //    foreach (KeyValuePair<string, OPCServerInfo> opcInfoPairs in OPCAttributeDic)
        //    {
        //        result.Add(opcInfoPairs.Key, opcInfoPairs.Value.TurnToPB());
        //    }
        //    return result;
        //}
        //public PBOPCInfo GetPBOPCServer()
        //{
        //    PBOPCInfo data = new PBOPCInfo();
        //    foreach (KeyValuePair<string, OPCServerInfo> opcInfoPairs in OPCAttributeDic)
        //    {
        //        data.OPCInfoMap.Add(opcInfoPairs.Key, opcInfoPairs.Value.TurnToPB());
        //    }
        //    return data;
        //}
        //public void RestoreOPCServerInfo(PBOPCInfo pBOPCInfo)
        //{
        //    if (pBOPCInfo == null || pBOPCInfo.OPCInfoMap == null)
        //    {
        //        return;
        //    }
        //    MapField<string, PBOPCServerInfo> map = pBOPCInfo.OPCInfoMap;
        //    OPCAttributeDic.Clear();
        //    foreach (KeyValuePair<string, PBOPCServerInfo> opcInfoPair in map)
        //    {
        //        OPCServerInfo opcinfo = new OPCServerInfo();
        //        OPCAttributeDic.Add(opcInfoPair.Key, opcinfo);
        //        OPCAttributeDic[opcInfoPair.Key].GetData(opcInfoPair.Value);
        //    }
        //}
        #endregion
    }
}
