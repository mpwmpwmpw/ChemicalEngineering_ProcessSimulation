using System;
using System.Collections.Generic;
using System.Linq;
using OPCAutomation;

namespace DiagramDemoModel
{
    public class OPCServerInfo
    {
        //存储OPCServer类
        public OPCServer opcServer { get; set; } = new OPCServer();
        public void SetopcGroup()
        {
            opcGroup = opcServer.OPCGroups.Add("ff");
        }
        public OPCGroup opcGroup { get; private set; }
        public void SetopcItems()
        {
            opcItems = opcGroup.OPCItems;
        }
        public OPCItems opcItems { get; private set; }
        public void SetBrower()
        {
            Brower = opcServer.CreateBrowser();
        }
        public OPCBrowser Brower { get; private set; }
        //PLC数据存储数组
        public List<OPCModel> OPCList { get; set; } = new List<OPCModel>();
        //OPC通信服务器数组
        public Array serverHandle;
        //获取用户选择的服务器对象
        public void GetServer()
        {
            Server = opcServer.ServerName;
        }
        public void GetIPName(string IPName)
        {
            this.IPName = IPName;
        }
        //存储IP名
        public string IPName { get; private set; } = string.Empty;
        //存储服务器名
        public string Server { get; private set; } = string.Empty;
        //获取用户选择的Branch枝点
        public string Branch { get; set; } = string.Empty;
        //获取用户数据获取方式
        public int ProgressMode { get; set; } = 0;
        //订阅的变量总数
        public int ItemNum { get; set; } = 0;
        //获取变量的名称
        public List<string> ItemList = new List<string>();



        //public PBOPCServerInfo TurnToPB()
        //{
        //    PBOPCServerInfo info = new PBOPCServerInfo();
        //    info.IPName = this.IPName;
        //    info.Server = this.Server;
        //    info.ProgressMode = this.ProgressMode;
        //    info.ItemNum = this.ItemNum;
        //    List<string> tempPBItemList = new List<string>();
        //    foreach (OPCModel item in this.OPCList)
        //    {
        //        tempPBItemList.Add(item.Name);
        //    }
        //    info.ItemList.Add(tempPBItemList);
        //    return info;
        //}


        //public void GetData(PBOPCServerInfo pBOPCServerInfo)
        //{
        //    if (pBOPCServerInfo == null)
        //    {
        //        return;
        //    }
        //    this.IPName = pBOPCServerInfo.IPName;
        //    this.Server = pBOPCServerInfo.Server;
        //    this.ProgressMode = pBOPCServerInfo.ProgressMode;
        //    this.ItemNum = pBOPCServerInfo.ItemNum;
        //    foreach (string item in pBOPCServerInfo.ItemList.ToList<string>())
        //    {
        //        OPCModel opc = new OPCModel();
        //        opc.Name = item;
        //        this.OPCList.Add(opc);
        //    }
        //}
    }
}
