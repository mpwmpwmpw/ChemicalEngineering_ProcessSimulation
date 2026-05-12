using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    /// <summary>
    /// 全局类，全局参数考虑放这里
    /// </summary>
    public static class Globe
    {
        #region 用户权限相关
        // 超级管理员用户名和初始密码，直接写入代码中，暂时不能修改
        public static string Globe_AdaminName = "adamin";
        public static string Globe_AdaminPassword = "herewego!1234";

        //存入当前用户的权限
        public static string Globe_UserRight = string.Empty;


        #endregion

        #region 日志参数
        public enum LogLevel
        {
            none,
            info,
            warn,
            error,
        }

        public static LogLevel Globe_LogLv { get; set; } = LogLevel.error;
        #endregion

        public static string Globe_ProjectName = String.Empty;

        public static string Globe_ProjectPath = String.Empty;
    }
}
