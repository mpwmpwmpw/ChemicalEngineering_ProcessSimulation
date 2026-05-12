using Common;
using DiagramDemoModel;
using ProgressControl.Protos;
using System;
using System.Collections.Generic;
using System.Timers;

namespace DiagramDemo.BLL
{
    public class Manager : SingleInstance<Manager>
    {
        // 当前用户名，密码
        public string UserName = string.Empty;
        public string Password = string.Empty;
        #region 超级管理员
        //将超级管理员用户名和密码存储在内存中
        public string AdminUserName = "admin";
        public string AdminUserPassword = "herewego!1234";
        #endregion
        //存入当前用户的权限
        public string UserRight = string.Empty;
        //存储当前所有用户的信息
        public List<UserModel> UserList { get; private set; } = new List<UserModel>();
        private static System.Timers.Timer aTimer;
        private static readonly object locker = new object();
        MysqlManager _mysqlMgr;
        private Manager()
        {
            _mysqlMgr = MysqlManager.Instance;
        }

        public PBUserInfo GetPBUserInfo()
        {
            PBUserInfo data = new PBUserInfo();
            data.UserName = this.UserName;
            data.Password = this.Password;
            data.UserRight = this.UserRight;
            return data;
        }
        public void RestoreUserInfo(PBUserInfo data)
        {
            if (data == null)
            {
                Common.Log.LogHelper.Error("RestoreUserInfo Null");
                return;
            }
            this.UserName = data.UserName;
            this.Password = data.Password;
            this.UserRight = data.UserRight;
        }
        public static void timer_Tick()
        {
            aTimer = new System.Timers.Timer(5000);
            aTimer.AutoReset = true;
            aTimer.Enabled = true;
            aTimer.Elapsed += new ElapsedEventHandler(DoTask);
        }
        public static void DoTask(object sender, EventArgs e)
        {
        }
    }
}
