using log4net;
using log4net.Appender;
using ProgressControl.BLL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Common.Globe;

namespace Common.Log
{
    public class LogHelper
    {
        // 日志文件夹
        private static string filePath = AppDomain.CurrentDomain.BaseDirectory + @"\Logs\";
        // 二级日志文件夹，即一级文件夹里以年月命名
        private static string secondaryFilePath = String.Empty;
        // 指定的记录器
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger("mylog4");
        static LogHelper()
        {
            //使用指定的log4配置文件配置log4
            log4net.Config.XmlConfigurator.Configure(new FileInfo("log4net.config"));
            RefreshSecondaryFilePath();
            //查看文件夹是否存在，不存在就创建
            if (!Directory.Exists(secondaryFilePath))
            {
                Directory.CreateDirectory(secondaryFilePath);
            }
            EventCenter.Instance.AddListener(EventNames.OnNewDay, RefreshSecondaryFilePath);
        }

        ~LogHelper()
        {
            EventCenter.Instance.RemoveListener(EventNames.OnNewDay, RefreshSecondaryFilePath);
        }

        public static void RefreshSecondaryFilePath(Object ob = null)
        {
            DateTime dateTime = DateTime.Now;
            secondaryFilePath = filePath + dateTime.Year + "年" + dateTime.Month + "月\\";
        }

        /// <summary>
        /// 记录日志
        /// </summary>
        /// <param name="msg"></param>
        /// <param name=""></param>
        private static void WriteLog(string msg, bool isWrite, Action<object> action)
        {
            if (isWrite)
            {
                //日志名字
                string filename = "日志_" + DateTime.Now.ToString("yyyy年MM月dd日") + ".log";
                //默认的log4实例
                var repository = LogManager.GetRepository();
                #region 记录日志
                var appenders = repository.GetAppenders();
                if (appenders.Length > 0)
                {
                    RollingFileAppender targetApder = null;
                    foreach (var Apder in appenders)
                    {
                        if (Apder.Name == "mylog4")
                        {
                            targetApder = Apder as RollingFileAppender;
                            break;
                        }
                    }
                    if (targetApder.Name == "mylog4")//如果是文件输出类型日志，则更改输出路径
                    {
                        if (targetApder != null)
                        {
                            if (!targetApder.File.Contains(filename))
                            {
                                targetApder.File = secondaryFilePath + filename;
                                targetApder.ActivateOptions();
                            }
                        }
                    }
                }
                #endregion
                action(msg);
            }
        }

        #region 类型
        /// <summary>
        /// 错误
        /// </summary>
        public static void Error(string msg)
        {
            if (Globe.Globe_LogLv != LogLevel.error)
            {
                return;
            }
            WriteLog(msg, true, log.Error);
        }
        /// <summary>
        /// 信息
        /// </summary>
        public static void Info(string msg)
        {
            if (Globe.Globe_LogLv == LogLevel.none)
            {
                return;
            }
            WriteLog(msg, true, log.Info);
        }
        /// <summary>
        /// 警告
        /// </summary>
        public static void Warnning(string msg)
        {
            if (Globe.Globe_LogLv == LogLevel.none || Globe.Globe_LogLv == LogLevel.info)
            {
                return;
            }
            WriteLog(msg, true, log.Warn);
        }
        #endregion
    }
}

