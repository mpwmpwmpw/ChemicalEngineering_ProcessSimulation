using System.Data;
using Common;
using System;
using DiagramDemoModel;
using System.Collections.Generic;
using System.Linq;
using ProgressControl.Protos;
using static DiagramDemo.BLL.MysqlStoreEnum;

namespace DiagramDemo.BLL
{
    public class MysqlManager : SingleInstance<MysqlManager>
    {
        private MysqlManager()
        { }
        public string SqlName = string.Empty;
        //存储布尔类型的数值用于确定当前与数据库的连接是否正常
        public bool IsConnection = false;
        #region 数据库连接参数
        //数据库服务器
        public string MysqlServer = string.Empty;
        //数据库端口号
        public string MysqlPort = string.Empty;
        //数据库用户名
        public string MysqlUserName = string.Empty;
        //数据库连接密码
        public string MysqlPassword = string.Empty;

        // 数据库登录
        public void LoginMysql(string mysqlServer, string mysqlPort, string mysqlUserName, string mysqlPassword, bool isConnection = true)
        {
            MysqlServer = mysqlServer;
            MysqlPort = mysqlPort;
            MysqlUserName = mysqlUserName;
            MysqlPassword = mysqlPassword;
            IsConnection = isConnection;

            CreateStore(StoreEnum.propattribute);
            CreateTable(StoreEnum.user, "user");
            GetData(StoreEnum.user, "user");
        }
        #endregion
        #region 连接语句
        /// <summary>
        /// （除增删改），返回布尔值
        /// </summary>
        /// <param name="connStr"></param>
        /// <param name="sql"></param>
        /// <returns></returns>
        public bool IsConnect(string server, string port, string username, string password)
        {
            //判断是否能连接
            string sqlConn = "server=" + server + ";port=" + port + ";user=" + username + ";password=" + password + ";";
            string sql = "show databases;";
            if (MysqlHelper.ExecuteScalar(sqlConn, sql, null) != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion
        #region 创建数据库
        /// <summary>
        /// 在软件初始化的时候判断数据库是否存在存储数据的库
        /// </summary>
        /// <param name="databasename">库名，如：plc，user,signal</param>
        public void CreateStore(StoreEnum m)
        {
            string sqlConn = "server=" + MysqlServer + ";port=" + MysqlPort + ";user=" + MysqlUserName + ";password=" + MysqlPassword + ";";
            string sql = string.Format("SELECT * FROM information_schema.SCHEMATA where SCHEMA_NAME='{0}';", m);
            if (MysqlHelper.ExecuteScalar(sqlConn, sql, null) != null)
            {
                return;
            }
            else
            {
                if (MysqlHelper.ExecuteNonQuery(sqlConn, string.Format("CREATE DATABASE {0};", m), null) > 0)
                {
                    return;
                }
            }
        }
        #endregion
        #region 密码修改
        /// <summary>
        /// 修改数据库登录密码
        /// </summary>
        /// <param name="newpassword"></param>
        public void ResetPassword(string newpassword)
        {
            //执行语句，设计语句。
            string sqlConn = "server=" + MysqlServer + ";port=" + MysqlPort + ";user=" + MysqlUserName + ";password=" + MysqlPassword + ";";
            string sql = "ALTER USER 'root'@'localhost' IDENTIFIED BY '" + newpassword + "';";
            MysqlHelper.ExecuteNonQuery(sqlConn, sql, null);
            string sqll = "flush privileges;";
            MysqlHelper.ExecuteNonQuery(sqlConn, sqll, null);
            Instance.MysqlPassword = newpassword;
        }

        #endregion
        #region 表操作
        /// <summary>
        /// 创建表
        /// </summary>
        /// <param name="type">数据库的类型</param>
        /// <param name="databasename">数据库库名</param>
        /// <param name="tablename">数据库表名</param>
        public void CreateTable(StoreEnum m, string tablename)
        {
            string sql;
            string connStr = "server=" + Instance.MysqlServer + ";port=" + Instance.MysqlPort + ";database =" + m + ";user =" + Instance.MysqlUserName + ";password =" + Instance.MysqlPassword + ";";
            switch (m)
            {
                case StoreEnum.user:
                    sql = "SELECT * FROM information_schema.TABLES where table_name='" + tablename + "' and TABLE_SCHEMA='" + m + "';";
                    break;
                default:
                    sql = "SELECT * FROM information_schema.TABLES where table_name='" + SqlName + "" + tablename + "' and TABLE_SCHEMA='" + m + "';";
                    break;
            }
            if (MysqlHelper.ExecuteScalar(connStr, sql, null) != null)
            {
                return;
            }
            else
            {
                switch (m)
                {
                    //    //数据为PLC数据，存储PLC信号表数据
                    //    case StoreEnum.plc:
                    //        MysqlHelper.ExecuteNonQuery(connStr, "CREATE TABLE `" + SqlName + "" + tablename + "`(OPCId int(11) NOT NULL AUTO_INCREMENT,OPCTime timestamp,OPCQulity varchar(32),OPCNum varchar(32),primary key(OPCId))default charset = utf8;", null);
                    //        break;
                    //    //数据为信号数据，存储信号信号表数据
                    //    case StoreEnum.SignalHLibrary:
                    //        MysqlHelper.ExecuteNonQuery(connStr, "CREATE TABLE `" + SqlName + "" + tablename + "`(SignalId int(11) NOT NULL AUTO_INCREMENT,SignalTime timestamp,SignalValue varchar(32),FilterBeforeNum varchar(32), primary key(SignalId))default charset = utf8;", null);
                    //        break;
                    //    //数据为信号数据，存储信号信号表数据
                    //    case StoreEnum.SignalRTLibrary:
                    //        MysqlHelper.ExecuteNonQuery(connStr, "CREATE TABLE `" + SqlName + "" + tablename + "`(SignalId int(11)NOT NULL AUTO_INCREMENT,SignalTime timestamp,SignalValue varchar(32),FilterBeforeNum varchar(32), primary key(SignalId))default charset = utf8;", null);
                    //        break;
                    //    //数据为用户数据，存储用户表数据
                    case StoreEnum.user:
                        MysqlHelper.ExecuteNonQuery(connStr, "CREATE TABLE `" + tablename + "`(username varchar(32), password varchar(32),identity varchar(32),primary key(username))default charset = utf8;", null);
                        break;
                    default:
                        MysqlHelper.ExecuteNonQuery(connStr, "CREATE TABLE `" + SqlName + "" + tablename + "`(OPCId int(11) NOT NULL AUTO_INCREMENT,OPCTime timestamp,OPCQulity varchar(32),OPCNum varchar(32),primary key(OPCId))default charset = utf8;", null);
                        break;
                }
            }
        }
        /// <summary>
        /// 获取表中的所有数据
        /// </summary>
        /// <param name="tablename">表名</param>
        /// <returns></returns>
        public DataTable GetData(StoreEnum m, string tablename)
        {
            string sqlConn = "server = " + MysqlServer + "; port = " + MysqlPort + "; user = " + MysqlUserName + "; database =" + m + ";password = " + MysqlPassword + "; database=user;Charset=utf8;Allow User Variables=True;";
            //string sqlstr = string.Format("SELECT * FROM {0};", tablename);
            string sqlstr = "SELECT * FROM  `" + tablename + "`;";
            DataTable data = MysqlHelper.GetDataTable(sqlConn, sqlstr, null);
            Manager.Instance.UserList.Clear();
            if (m == StoreEnum.user)
            {
                foreach (DataRow item in data.Rows)
                {
                    //实例化一个UserModel类的对象
                    UserModel model = new UserModel
                    {
                        UserName = item[0].ToString(),
                        Password = item[1].ToString(),
                        Right = item[2].ToString()
                    };
                    Manager.Instance.UserList.Add(model);
                }
                return data;
            }
            return data;
        }
        /// <summary>
        /// 删除表操作
        /// </summary>
        /// <param name="tablename">表名</param>
        public void DeleteTable(StoreEnum m, string tablename)
        {
            string sqlConn = "server = " + MysqlServer + "; port = " + MysqlPort + "; user = " + MysqlUserName + ";database =" + m + "; password = " + MysqlPassword + ";";
            string sqlstr = string.Format("drop table if exists `" + SqlName + tablename + "`;");
            MysqlHelper.ExecuteNonQuery(sqlConn, sqlstr, null);
        }
        /// <summary>
        /// 清除表内所有数据
        /// </summary>
        /// <param name="databasename">库名</param>
        /// <param name="tablename">表名</param>
        public void ClearTableData(StoreEnum m, string tablename)
        {
            string sqlConn = "server = " + MysqlServer + "; port = " + MysqlPort + "; user = " + MysqlUserName + "; password = " + MysqlPassword + "; database=user;Charset=utf8;Allow User Variables=True;";
            string sqlstr = "TRUNCATE TABLE " + m + "." + tablename + ";";
            MysqlHelper.ExecuteNonQuery(sqlConn, sqlstr, null);
        }
        /// <summary>
        /// 获取表中的列名数组
        /// </summary>
        /// <param name="m"></param>
        /// <param name="tablename"></param>
        /// <returns></returns>
        public string[] GetColumnName(StoreEnum m, string tablename)
        {
            string sqlConn = "server =" + MysqlServer + ";port = " + MysqlPort + ";database = " + m + ";user = " + MysqlUserName + ";password = " + MysqlPassword + ";";
            string sqlstr = "SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = '" + m + "' AND TABLE_NAME = '" + SqlName + "" + tablename + "' ; ";
            DataTable data = MysqlHelper.GetDataTable(sqlConn, sqlstr, null);
            // 将data转数组
            if (data == null || data.Rows.Count == 0)
            {
                return null;
            }
            else
            {
                string[] sr1 = new string[data.Rows.Count];
                for (int i = 0; i < data.Rows.Count; i++)
                {
                    sr1[i] = data.Rows[i][0].ToString();
                }
                return sr1;
            }
        }
        /// <summary>
        /// 返回数据库表的行数
        /// </summary>
        /// <param name="m"></param>
        /// <param name="tablename"></param>
        /// <returns></returns>
        public int RowNum(StoreEnum m, string tablename)
        {
            string connStr = "server =" + Instance.MysqlServer + ";port = " + Instance.MysqlPort + ";database = " + m + ";user = " + Instance.MysqlUserName + ";password = " + Instance.MysqlPassword + ";";
            string sql = "SELECT count(1) AS count FROM `" + SqlName + "" + tablename + "`;";
            return Convert.ToInt32(MysqlHelper.ExecuteScalar(connStr, sql, null));
        }
        /// <summary>
        /// 根据时间戳更新目标行数据
        /// </summary>
        /// <param name="m"></param>
        /// <param name="tablename"></param>
        /// <param name="paramterlist"></param>
        /// <param name="linenum"></param>
        public void UpdateRowDate(StoreEnum m, string tablename, string[] paramterlist, string timestamp, string username)
        {
            string connStr = "server =" + Instance.MysqlServer + ";port = " + Instance.MysqlPort + ";database = " + m + ";user = " + Instance.MysqlUserName + ";password = " + Instance.MysqlPassword + ";";
            switch (m)
            {
                case StoreEnum.user:
                    string sql1 = "UPDATE `" + tablename + "` VALUES('" + paramterlist[0] + "','" + paramterlist[1] + "','" + paramterlist[2] + "');";
                    MysqlHelper.ExecuteNonQuery(connStr, sql1, null);
                    break;
                default:
                    //创建个人物性库
                    break;
            }
        }
        #endregion
        #region 行操作
        /// <summary>
        /// 添加行数据，根据不同的表行数据中的列数有所区别
        /// </summary>
        /// <param name="databasename">库名</param>
        /// <param name="tablename">表名</param>
        /// <param name="paramterlist">参数数组</param>
        public void AddRowData(StoreEnum m, string tablename, string[] paramterlist)
        {
            string connStr = "server =" + Instance.MysqlServer + ";port = " + Instance.MysqlPort + ";database = " + m + ";user = " + Instance.MysqlUserName + ";password = " + Instance.MysqlPassword + ";";
            switch (m)
            {
                case StoreEnum.user:
                    string sql1 = "INSERT INTO `" + tablename + "` VALUES('" + paramterlist[0] + "','" + paramterlist[1] + "','" + paramterlist[2] + "');";
                    MysqlHelper.ExecuteNonQuery(connStr, sql1, null);
                    break;
                //case StoreEnum.plc:
                //    string sql2 = "INSERT INTO `" + SqlName + "" + tablename + "`(OPCTime,OPCQulity,OPCNum) VALUES('" + paramterlist[0] + "','" + paramterlist[1] + "','" + paramterlist[2] + "');";        
                //    if (RowNum(m, tablename) < 17280)
                //    {
                //        MysqlHelper.ExecuteNonQuery(connStr, sql2, null);
                //    }
                //    else
                //    {
                //        UpdateRowDate(m, tablename, paramterlist, GetSequenceData(m, tablename, 1, "OPCTime", "OPCTime"),null);
                //    }
                //    break;
                default:
                    //string sql3 = "INSERT INTO `" + SqlName + "" + tablename + "`(SignalTime,SignalValue,FilterBeforeNum) VALUES('" + paramterlist[0] + "','" + paramterlist[1] + "','" + paramterlist[2] + "');"; 
                    //if (RowNum(m, tablename) < 17280)
                    //{
                    //    MysqlHelper.ExecuteNonQuery(connStr, sql3, null);
                    //}
                    //else
                    //{
                    //    UpdateRowDate(m, tablename, paramterlist, GetSequenceData(m, tablename, 1, "SignalTime", "SignalTime"),null);
                    //}
                    //添加物性的行数据
                    break;
            }
        }
        /// <summary>
        /// 删除行数据    
        /// </summary>
        /// <param name="databasename">库名</param>
        /// <param name="tablename">表名</param>
        /// <param name="id">行号</param>
        public void DeleteRowData(StoreEnum m, string tablename, string username)
        {
            string connStr = "server = " + Instance.MysqlServer + ";port = " + Instance.MysqlPort + ";database = " + m + ";user = " + Instance.MysqlUserName + ";password = " + Instance.MysqlPassword + "";
            string sql = "DELETE FROM " + tablename + " where username= '" + username + "'; ";
            MysqlHelper.ExecuteNonQuery(connStr, sql, null);
        }
        /// <summary>
        /// 返回规定倒数第几行的数据
        /// </summary>
        /// <param name="databasename">库名</param>
        /// <param name="tablename">表名</param>
        /// <param name="linenum">倒数的行号</param>
        /// <returns></returns>
        public DataTable GetPrescriRowData(StoreEnum m, string tablename, int linenum, string key)
        {
            string connStr = "server =" + MysqlServer + ";port = " + MysqlPort + ";database = " + m + ";user = " + MysqlUserName + ";password = " + MysqlPassword + ";";
            string sql = "select * from `" + SqlName + "" + tablename + "` order by " + key + " desc limit " + linenum + ";";
            DataTable data = MysqlHelper.GetDataTable(connStr, sql, null);
            return data;
        }
        /// <summary>
        /// 按规定返回顺序第几行
        /// </summary>
        /// <param name="m"></param>
        /// <param name="tablename"></param>
        /// <param name="linenum"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public DataTable GetSequenceRowData(StoreEnum m, string tablename, int linenum, string key)
        {
            string connStr = "server =" + Instance.MysqlServer + ";port = " + Instance.MysqlPort + ";database = " + m + ";user = " + Instance.MysqlUserName + ";password = " + Instance.MysqlPassword + ";";
            string sql = "select * from `" + SqlName + "" + tablename + "` order by " + key + " limit " + linenum + ";";
            DataTable data = MysqlHelper.GetDataTable(connStr, sql, null);
            return data;
        }
        /// <summary>
        /// 根据用户名更新目标行数据
        /// </summary>
        /// <param name="m"></param>
        /// <param name="tablename"></param>
        /// <param name="paramterlist"></param>
        /// <param name="linenum"></param>
        public void UpdateUserRowDate(StoreEnum m, string tablename, string[] paramterlist, string username)
        {
            string connStr = "server =" + Instance.MysqlServer + ";port = " + Instance.MysqlPort + ";database = " + m + ";user = " + Instance.MysqlUserName + ";password = " + Instance.MysqlPassword + ";";
            string sql1 = "UPDATE `" + tablename + "`SET identity = '" + paramterlist[2] + "'  where username ='" + username + "' ;";
            string sql2 = "UPDATE `" + tablename + "`SET password = '" + paramterlist[1] + "'  where username ='" + username + "' ;";
            string sql3 = "UPDATE `" + tablename + "`SET username = '" + paramterlist[0] + "'  where username ='" + username + "' ;";
            MysqlHelper.ExecuteNonQuery(connStr, sql1, null);
            MysqlHelper.ExecuteNonQuery(connStr, sql2, null);
            MysqlHelper.ExecuteNonQuery(connStr, sql3, null);
        }
        #endregion
        #region 列操作
        /// <summary>
        /// 获取某一表中一定范围内的某一列的值
        /// </summary>
        /// <param name="databasename"></param>
        /// <param name="tablename"></param>
        /// <param name="begintime"></param>
        /// <param name="endtime"></param>
        public void GetColumnData(StoreEnum m, string tablename, string begintime, string endtime)
        {

        }
        #endregion
        #region 单元格操作
        /// <summary>
        /// 对某一格进行修改操作
        /// </summary>
        /// <param name="tablename">表名</param>
        /// <param name="paramterlist">参数数组</param>
        public void CellModify(StoreEnum m, string tablename, List<string> paramterlist)
        {
            string sqlConn = "server=" + MysqlServer + ";port=" + MysqlPort + ";user=" + MysqlUserName + ";password=" + MysqlPassword + ";database = " + tablename + ";database = " + m + ";";
            switch (tablename)
            {
                case "plc":
                    string sql = "update " + tablename + " set " + paramterlist[0] + "=" + paramterlist[1] + "  where id=" + paramterlist[2] + "; ";
                    MysqlHelper.ExecuteNonQuery(sqlConn, sql, null);
                    break;
            }
        }
        /// <summary>
        /// 根据主键获取单元格 数值数据
        /// </summary>
        /// <param name="databasename">库名</param>
        /// <param name="tablename">表名</param>
        /// <param name="columnname">列名</param>
        /// <param name="rowname">行名</param>
        //public MySqlDataReader GetValue(StoreEnum m, string tablename, string primarykey)
        public string GetValue(StoreEnum m, string tablename, string primarykey)
        {
            //根据数据库库名和表名，获取时间戳名字，获取数值
            string sqlConn = "server=" + MysqlServer + ";port=" + MysqlPort + ";user=" + MysqlUserName + ";password=" + MysqlPassword + ";database = " + m + ";";
            switch (m)
            {
                //case StoreEnum.plc:
                //    string sql = "SELECT OPCNum FROM`" + tablename + "` where OPCTime= " + primarykey + ";";
                //    return MysqlHelper.ExecuteReader(sqlConn, CommandType.Text, sql, null).ToString();
                //case StoreEnum.SignalRTLibrary:
                //    string sql1 = "SELECT SignalValue FROM`" + tablename + "` where SignalTime= " + primarykey + ";";
                //    return MysqlHelper.ExecuteReader(sqlConn, CommandType.Text, sql1, null).ToString();
                //case StoreEnum.SignalHLibrary:
                //    string sql2 = "SELECT SignalValue FROM`" + tablename + "` where SignalTime= " + primarykey + ";";
                //    return MysqlHelper.ExecuteReader(sqlConn, CommandType.Text, sql2, null).ToString();
                default:
                    return null;

            }
        }
        /// <summary>
        /// 根据主键获取滤波前数据
        /// </summary>
        /// <param name="m"></param>
        /// <param name="tablename"></param>
        /// <param name="primarykey"></param>
        /// <returns></returns>
        public string GetFilterValue(StoreEnum m, string tablename, string primarykey)
        {
            //根据数据库库名和表名，获取时间戳名字，获取数值
            string sqlConn = "server=" + MysqlServer + ";port=" + MysqlPort + ";user=" + MysqlUserName + ";password=" + MysqlPassword + ";database = " + m + ";";
            string sql1 = "SELECT FilterBeforeNum FROM`" + tablename + "` where Primarykey= " + primarykey + ";";
            return MysqlHelper.ExecuteReader(sqlConn, CommandType.Text, sql1, null).ToString();
        }
        /// <summary>
        /// 修改单元数据
        /// </summary>
        /// <param name="databasename">库名</param>
        /// <param name="tablename">表名</param>
        /// <param name="columnname">列名</param>
        /// <param name="id">行号</param>
        /// <param name="updatevalue">修改值</param>
        public void UpdateData(StoreEnum m, string tablename, string columnname, string id, string updatevalue)
        {
            string connStr = "server = " + Instance.MysqlServer + ",port = " + Instance.MysqlPort + ",database = " + m + ",user = " + Instance.MysqlUserName + ",password = " + Instance.MysqlPassword + "";
            string sql = "UPDATE " + tablename + " SET " + columnname + "=" + updatevalue + " WHERE id=" + id + ";";
            MysqlHelper.ExecuteNonQuery(connStr, sql, null);
        }
        /// <summary>
        /// 获取列名倒序查询具体列名
        /// </summary>
        /// <param name="m"></param>
        /// <param name="tablename"></param>
        /// <param name="linenum"></param>
        /// <param name="key"></param>
        /// <param name="columnname"></param>
        /// <returns></returns>
        public string GetPrescriData(StoreEnum m, string tablename, int linenum, string columnname = "SignalValue", string key = "SignalTime")
        {
            if (GetPrescriRowData(m, tablename, linenum, key) == null)
            {
                return string.Empty;
            }
            DataTable data = GetPrescriRowData(m, tablename, linenum, key);
            try
            {
                for (int i = 0; i < data.Columns.Count; i++)
                {
                    if (data.Columns[i].ColumnName == columnname)
                    {
                        return data.Rows[data.Rows.Count - 1][i].ToString();
                    }
                }
            }
            catch
            {
                return string.Empty;
            }
            return string.Empty;
        }
        /// <summary>
        /// 根据列名顺序查询列
        /// </summary>
        /// <param name="m"></param>
        /// <param name="tablename"></param>
        /// <param name="linenum"></param>
        /// <param name="columnname"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public string GetSequenceData(StoreEnum m, string tablename, int linenum, string columnname = "SignalTime", string key = "SignalTime")
        {
            if (GetSequenceRowData(m, tablename, linenum, key) == null)
            {
                return string.Empty;
            }
            DataTable data = GetSequenceRowData(m, tablename, linenum, key);
            try
            {
                for (int i = 0; i < data.Columns.Count; i++)
                {
                    if (data.Columns[i].ColumnName == columnname)
                    {
                        return data.Rows[0][i].ToString();
                    }
                }
            }
            catch
            {
                return string.Empty;
            }
            return string.Empty;
        }
        #endregion
        #region double类型的二维数组与字符串类型互相转换
        /// <summary>
        /// 把各项列表数据拼接成一个字符串(用某个符号作为分隔符)存储在数据库的一个字段中
        /// </summary>
        /// <param name="doublearray">double类型的双数组</param>
        public string FormatConversion(double[,] doublearray)
        {
            string tree = string.Empty;
            for (int i = 0; i < doublearray.GetLength(0); i++)
            {
                for (int j = 0; j < doublearray.GetLength(1); j++)
                {
                    tree += "" + doublearray[i, j] + "";
                    if (j < doublearray.GetLength(1) - 1)
                    {
                        tree += ",";
                    }
                    else
                    {
                        tree += "#";
                    }
                }
            }
            return tree;
        }
        /// <summary>
        /// 将字符串转换成二维数组
        /// </summary>
        /// <param name="originalstring"></param>
        /// <returns></returns>
        /// <exception cref="IndexOutOfRangeException"></exception>
        #endregion
        public PBMysqlLoginData GetPBMysqlLoginData()
        {
            PBMysqlLoginData data = new PBMysqlLoginData();
            data.MysqlPassword = MysqlPassword;
            data.MysqlPort = MysqlPort;
            data.MysqlServer = MysqlServer;
            data.MysqlUserName = MysqlUserName;
            return data;
        }
        public void RestorePBMysqlLoginData(PBMysqlLoginData data)
        {
            if (data == null)
            {
                Common.Log.LogHelper.Error("RestorePBMysqlLoginData Null");
                return;
            }
            MysqlPassword = data.MysqlPassword;
            MysqlPort = data.MysqlPort;
            MysqlServer = data.MysqlServer;
            MysqlUserName = data.MysqlUserName;
        }
    }
}
