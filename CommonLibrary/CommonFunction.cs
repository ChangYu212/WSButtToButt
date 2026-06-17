using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CommonLibrary
{
    public class CommonFunction
    {
        public static bool SelectLimit(string uIP, PackSoapHeader header, LoadSettingsCollection LSC)
        {
            bool bl = false;
            foreach (string key in LSC.Settings.Keys)
            {
                string[] sArray = LSC[key].Split(';');
                if (sArray[0].Split('=')[1] == uIP)
                {
                    if (key=="admin")
                    {
                        bl = true;
                        break;
                    }
                    if (header.UserName == sArray[1].Split('=')[1] & header.PassWord == sArray[2].Split('=')[1])
                    {
                        bl = true;
                        break;
                    }
                }
            }
            return bl;
        }
        public static bool CheckInterView( LoadSettingsCollection LSC,string uIP, PackSoapHeader header,string info,ref string errMsg)
        {
            bool bl = true;
            if (!SelectLimit(uIP, header, LSC))
            {
                errMsg = "NoPermission";
                bl = false;
            }
            if (!JsonSplit.IsJson(info))
            {
                errMsg = "ReceiveJsonError";
                bl = false;
            }
            return  bl;
        }

        //czw 20200522 记录日志
        public static bool LogSave(List<LogEnty> listlog, PackSoapHeader AHeader,string InterfaceName, string datatype = "", string position = "")
        {
            bool result = true;
            SqlConnection con = SqlHelper.GetConnection("conn3");
            string username = "";
            string passwd = "";
            if (AHeader != null)
            {
                username = AHeader.UserName;
                passwd = AHeader.PassWord;
            }

            con.Open();
            SqlTransaction trans = con.BeginTransaction();
            SqlCommand cmd = new SqlCommand();
            cmd.Transaction = trans;

            try
            {
                for (int i = 0; i < listlog.Count; i++)
                {
                    string sqlStr = $"insert into TB_InterfaceLog (createtime,IP,direction,message,username,passwd,interfaceName,position,datatype)values ('{listlog[i].CreateTime}','{listlog[i].IP}','{listlog[i].Direction}','{listlog[i].Message}','{username}','{passwd}','{InterfaceName}','{position}','{datatype}')";
                    //int res = SqlHelper.ExecuteNonQuery(con, CommandType.Text, sqlStr);
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sqlStr;
                    int res = cmd.ExecuteNonQuery();
                    if (res <= 0)
                        result = false;
                }
                trans.Commit();
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                result = false;
                con.Close();
                trans.Rollback();
            }
            finally
            {
                con.Close();
                trans.Dispose();
                con.Dispose();
            }
                
            return result;


        }

        public static object getTrayStatus(string TrayNo,int DataType)
        {
            using (SqlConnection con = SqlHelper.GetConnection("conn3"))
            {
                string sql = $"select 1 from TB_Tray_index where Tf_TrayId='{TrayNo}' and Tf_Batchtype={DataType} and tf_TrayStat=1";
                object res = SqlHelper.ExecuteScalar(con, CommandType.Text, sql);
                return res;
            }
        }

        public static int CheckOutTray(string TrayNo, int DataType)
        {
            string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff");
            using (SqlConnection con = SqlHelper.GetConnection("conn3"))
            {
                string sql = $"update tb_Tray_Index set tf_CheckOutTime='{time}',tf_TrayStat=0 where tf_TrayId = '{TrayNo}'and Tf_Batchtype={DataType} ";
                int res = SqlHelper.ExecuteNonQuery(con, CommandType.Text, sql);
                return res;
            }
        }
    }
}
