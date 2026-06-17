using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Web.Services.Protocols;
using CommonLibrary;
using WSButtToButt.Log;

namespace WSButtToButt
{
    public class ReceiveJXSEnty
    {
        public string TrayCode { get; set; }
        public int DataType { get; set; }
    }
    public class ResultJXSCellEnty
    {
        public string BatchID { get; set; }
        public string CellSn { get; set; }
        public string ChannelNo { get; set; }
        public string Status { get; set; }
        public string Pick { get; set; }
        public string LoadType { get; set; }
    }
    public class ResultJXSEnty
    {
        public string TrayID { get; set; }
        public List<ResultJXSCellEnty> JXSData { get; set; }
    }

    public class ResultStatusEnty
    {
        public int status { get; set; }
    }
    /// <summary>
    /// WAGetTrayData 的摘要说明
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // 若要允许使用 ASP.NET AJAX 从脚本中调用此 Web 服务，请取消注释以下行。 
    // [System.Web.Script.Services.ScriptService]
    public class WSGetTrayData : System.Web.Services.WebService
    {
        public ResultJXSEnty TransResult(DataTable dt)
        {
            ResultJXSEnty rce = new ResultJXSEnty();
            rce.JXSData = new List<ResultJXSCellEnty>();
            foreach (DataRow dr in dt.Rows)
            {
                ResultJXSCellEnty rjce = new ResultJXSCellEnty();
                rce.TrayID = dr["ContainerCode"].ToString();
                rjce.BatchID = dr["BatchNo"].ToString();
                rjce.CellSn= dr["SerialNumber"].ToString();
                rjce.ChannelNo = dr["ChannelNo"].ToString();
                rjce.Status = dr["Status"].ToString();
                rjce.Pick = dr["Pick"].ToString();
                rjce.LoadType = dr["LoadType"].ToString();
                rce.JXSData.Add(rjce);
            }
            return rce;
        }

        public ResultStatusEnty TransResultStatus(DataTable dt)
        {
            ResultStatusEnty rce = new ResultStatusEnty();
            //foreach (DataRow dr in dt.Rows)
            //{
            //    rce.status = dr["tf_TrayStat"].ToString();
            //}
            if (dt.Rows.Count > 0)
            {
                rce.status = 1;
            }
            else
            {
                rce.status = 0;
            }
            
            return rce;
        }
        public PackSoapHeader Clientheader;
        [WebMethod(EnableSession = false)]
        [SoapHeader("Clientheader")]
        public string GetTrayDataByTrayCode(string Tray)
        {
            string userIP = HttpContext.Current.Request.UserHostAddress;
            string guid = DateTime.Now.ToString("ffffffddMMyyyyHHmmss");
            List<LogEnty> LogList = new List<LogEnty>();
            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "J-->H", Tray));
            string rtMsg = "";
            string errMsg = "";
            ReturnMessageEnty<ResultJXSEnty> rt = new ReturnMessageEnty<ResultJXSEnty>();
            rt.ResultCode = 0;
            rt.ResultMessage = "获取数据失败";
            rt.ResultData = null;
            ReceiveJXSEnty CE=new ReceiveJXSEnty();
            try
            {
                LoadSettingsCollection lsc = (ConfigurationManager.GetSection("ClientLists") as CustomerSection).LoadSettings;
                CE = JsonHelper.JsonToObject<ReceiveJXSEnty>(Tray);
                if (CommonFunction.CheckInterView(lsc,userIP, Clientheader, Tray, ref errMsg))
                { 
                    //if (Regex.IsMatch(CE.TrayCode, @"^TP\d{7}$")) czw 20200819
                    if (Regex.IsMatch(CE.TrayCode, @"^TP\d{8}$"))
                    {
                        SqlConnection con = SqlHelper.GetConnection("conn3");
                        string sqlStr = "";
                        if (CE.DataType == 2)
                        {
                            sqlStr = string.Format("select ContainerCode,BatchNo,SerialNumber,ChannelNo,[Status],Pick,LoadType " +
                                "from V_JXS where ContainerCode='{0}' order by ChannelNo asc", CE.TrayCode);
                        }
                        if (CE.DataType == 1)
                        {
                            sqlStr = string.Format("select ContainerCode,BatchNo,SerialNumber,ChannelNo,[Status],Pick,LoadType " +
                                "from V_HCPick where ContainerCode='{0}' order by ChannelNo asc", CE.TrayCode);
                        }
                        if (sqlStr != "")
                        {
                            DataSet ds = SqlHelper.ExecuteDataset(con, CommandType.Text, sqlStr);
                            rt.ResultData = TransResult(ds.Tables[0]);
                            rt.ResultCode = 1;
                            rt.ResultMessage = null;
                        }
                        else
                        {
                            errMsg = "ReceiveTrayDataTypeError";
                        }
                        
                    }
                    else
                    {
                        errMsg = "ReceiveTrayCodeError";
                    }
                }
            }
            catch (Exception E)
            {
                errMsg = string.Format("GetTrayDataByTrayCode:[{0}]", E.Message);
            }
            rt.ResultMessage = errMsg;
            rtMsg = JsonHelper.ObjectToJson(rt);
            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "H-->J", rtMsg));
            //HK2JXSLog lh = new HK2JXSLog("HK2JXS", "HK2JXS");
            //lh.CreateLogXml(LogList,null);

            //czw 20200522
            if (CE.DataType == 1)
                CommonFunction.LogSave(LogList, Clientheader, "机械手挑选日志", "化成");
            if (CE.DataType == 2)
                CommonFunction.LogSave(LogList, Clientheader, "机械手挑选日志", "分容");

            return rtMsg;
        }

        /// <summary>
        /// 获取托盘状态
        /// </summary>
        /// <param name="Tray"></param>
        /// <returns></returns>
        [WebMethod(EnableSession = false)]
        [SoapHeader("Clientheader")]
        public string GetTrayStaus(string Tray)
        {
            string userIP = HttpContext.Current.Request.UserHostAddress;
            string guid = DateTime.Now.ToString("ffffffddMMyyyyHHmmss");
            List<LogEnty> LogList = new List<LogEnty>();
            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "J-->H", Tray));
            string rtMsg = "";
            string errMsg = "";
            string datatypeName = "化成";
            ReturnMessageEnty<ResultStatusEnty> rt = new ReturnMessageEnty<ResultStatusEnty>();
            rt.ResultCode = 0;
            rt.ResultMessage = "获取数据失败";
            rt.ResultData = null;
            try
            {
                LoadSettingsCollection lsc = (ConfigurationManager.GetSection("ClientLists") as CustomerSection).LoadSettings;
                if (CommonFunction.CheckInterView(lsc, userIP, Clientheader, Tray, ref errMsg))
                {
                    ReceiveJXSEnty CE = JsonHelper.JsonToObject<ReceiveJXSEnty>(Tray);
                    int datatype = 0;
                    string regCode = "";
                    if (CE.DataType == 1)
                    {
                        datatype = 4;
                        datatypeName = "化成";
                        regCode = @"^(30|42)TP5\d{6}$";
                    }
                    else if (CE.DataType == 2)
                    {
                        datatype = 5;
                        datatypeName = "分容";
                        regCode = @"^(30|42)TP\d{7}$";
                    }
                    else
                    {
                        errMsg = "ReceiveTrayDataTypeError";
                    }
                    if (!string.IsNullOrEmpty(regCode) && datatype != 0)
                    {
                        if (Regex.IsMatch(CE.TrayCode, regCode))
                        {
                            if (CommonFunction.getTrayStatus(CE.TrayCode, datatype) != null)
                            {
                                rt.ResultData = null;
                                rt.ResultCode = 1;
                                rt.ResultMessage = null;
                            }
                        }
                        else
                        {
                            errMsg = "ReceiveTrayCodeError";
                        }
                    }
                }
            }
            catch (Exception E)
            {
                errMsg = string.Format("GetTrayStaus:[{0}]", E.Message);
            }


            rt.ResultMessage = errMsg;
            rtMsg = JsonHelper.ObjectToJson(rt);

            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "H-->J", rtMsg));
            CommonFunction.LogSave(LogList, Clientheader, "获取托盘状态日志",datatypeName);
            return rtMsg;
        }

        /// <summary>
        /// 注销托盘
        /// </summary>
        /// <param name="Tray"></param>
        /// <returns></returns>
        [WebMethod(EnableSession = false)]
        [SoapHeader("Clientheader")]
        public string CheckOutTray(string Tray)
        {
            string userIP = HttpContext.Current.Request.UserHostAddress;
            string guid = DateTime.Now.ToString("ffffffddMMyyyyHHmmss");
            List<LogEnty> LogList = new List<LogEnty>();
            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "J-->H", Tray));
            string rtMsg = "";
            string errMsg = "";
            string datatypeName = "";
            resEntity rt = new resEntity();
            rt.ResultCode = 0;
            rt.ResultMessage = "获取数据失败";
            rt.ResultData = null;
            try
            {
                LoadSettingsCollection lsc = (ConfigurationManager.GetSection("ClientLists") as CustomerSection).LoadSettings;
                if (CommonFunction.CheckInterView(lsc, userIP, Clientheader, Tray, ref errMsg))
                {
                    ReceiveJXSEnty CE = JsonHelper.JsonToObject<ReceiveJXSEnty>(Tray);
                    string regCode = "";
                    int datatype = 0;
                    if (CE.DataType == 1)
                    {
                        datatypeName = "化成";
                        datatype = 4;
                        regCode = @"^TP101\d{5}$"; //@"^(30|42)TP5\d{6}$";
                    }
                    else if (CE.DataType == 2)
                    {
                        datatypeName = "OCV4";
                        datatype = 5;
                        regCode = @"^TP102\d{5}$"; //@"^(30|42)TP\d{7}$";
                    }
                    else
                    {
                        errMsg = "ReceiveDataTypeError";
                    }

                    if (!string.IsNullOrEmpty(regCode) && !string.IsNullOrEmpty(CE.TrayCode) && datatype != 0)
                    {
                        if (Regex.IsMatch(CE.TrayCode, regCode))
                        {
                            if (CommonFunction.CheckOutTray(CE.TrayCode, datatype) != 0)
                            {
                                rt.ResultData = null;
                                rt.ResultCode = 1;
                                rt.ResultMessage = null;
                            }
                            else
                            {
                                errMsg = "TrayCode Null";
                            }
                        }
                        else
                        {
                            errMsg = "ReceiveTrayCodeError";
                        }
                    }
                }

                
            }
            catch (Exception E)
            {
                errMsg = string.Format("CheckOutTray:[{0}]", E.Message);
            }
            rt.ResultMessage = errMsg;
            rtMsg = JsonHelper.ObjectToJson(rt);

            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "H-->J", rtMsg));
            CommonFunction.LogSave(LogList, Clientheader, "托盘注销日志", datatypeName,"");

            return rtMsg;
        }

        public class resEntity
        {
            public int ResultCode { get; set; }
            public string ResultMessage { get; set; }
            public string ResultData { get; set; }
        }
    }
}
