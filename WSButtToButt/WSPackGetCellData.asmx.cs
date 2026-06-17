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
    public class ReceiveMessagePKEnty
    {
        public string CellSn { get; set; }
    }
    public class ResultMessagePKEnty
    {
        public string TrayID { get; set; }
        public string BatchID { get; set; }
        public string CellSn { get; set; }
        public string ChannelNo { get; set; }
        public string OCV3 { get; set; }
        public string IR3 { get; set; }
        public string OCV4 { get; set; }
        public string IR4 { get; set; }
        public string Capacity { get; set; }
        public string Capacity6 { get; set; }
        public string Capacity8 { get; set; }
        public string Capacity10 { get; set; }
        public string Voltage29 { get; set; }
        public string Voltage30 { get; set; }
        public string KVal { get; set; }
        public string CCP { get; set; }
        public string Capacity1 { get; set; }
        public string Capacity2 { get; set; }
    }

    public class ReceiveMessageEnty
    {
        public string CellSn { get; set; }
    }
    public class ReceiveMessageListEnty
    {
        public List<ReceiveMessageEnty> CellSnList { get; set; }
    }
    //czw 20200615
    public class ResultMessageEnty
    {
        public string CellSn { get; set; }
        public string Tag { get; set; }
        public string Pick { get; set; }
    }
    public class ResultMessageListEnty
    {
        public List<ResultMessageEnty> CellList { get; set; }
    }
    /// <summary>
    /// WSGetCellData 的摘要说明
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // 若要允许使用 ASP.NET AJAX 从脚本中调用此 Web 服务，请取消注释以下行。 
    // [System.Web.Script.Services.ScriptService]
    public class WSGetCellData : System.Web.Services.WebService
    {
        //czw 20200615
        public ResultMessageEnty TransResult(DataTable dt)
        {
            ResultMessageEnty rce = new ResultMessageEnty();
            foreach (DataRow dr in dt.Rows)
            {
                rce.CellSn = dr["CellSn"].ToString();
                rce.Tag = dr["Tag"].ToString();
                rce.Pick = dr["Pick"].ToString();
            }
            return rce;
        }
        public bool CheckCellSn(ReceiveMessageListEnty CE)
        {
            bool rt = true;
            foreach (ReceiveMessageEnty rme in CE.CellSnList)
            {
                if (!Regex.IsMatch(rme.CellSn, @"^[A-Z]{2}\d{2}[A-Z]\d{2}[A-Z]\d{5}$") &&
                  //!Regex.IsMatch(rme.CellSn, @"^[A-Z0-9]{3}C[A-GZ]\d{1}[A-Z0-9]{2}[A-Z0-9]{6}[1-9A-HJ-NPR-TV-Y][1-9A-C][0-9A-HJ-NPR-TV-Y]\d{7}$"))
                  //czw 20200826
                  !Regex.IsMatch(rme.CellSn, @"^[A-Z0-9]{3}C[A-GZ]\d{3}[A-Z0-9]{6}[1-9A-HJ-NPR-TV-Y][1-9A-Z][0-9A-HJ-NPR-TV-Y]\d{7}$"))
                {
                    rt = false;
                    break;
                }
            }
            return rt;
        }
        public PackSoapHeader Clientheader;

        /// <summary>
        /// 根据电池编码获取电池信息
        /// </summary>
        /// <param name="cell"></param>
        /// <returns></returns>
        [WebMethod(EnableSession = false)]
        [SoapHeader("Clientheader")]
        public string GetCellDataBySn(string cell)
        {
            string userIP = HttpContext.Current.Request.UserHostAddress;
            string guid = DateTime.Now.ToString("ffffffddMMyyyyHHmmss");
            List<LogEnty> LogList = new List<LogEnty>();
            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "J-->H", cell));
            string rtMsg = "";
            string errMsg = "";
            ReturnMessageEnty<ResultMessageListEnty> rt = new ReturnMessageEnty<ResultMessageListEnty>();
            rt.ResultCode = 0;
            rt.ResultMessage = "获取数据失败";
            rt.ResultData = null;
            try
            {
                CustomerSection cs = ConfigurationManager.GetSection("ClientLists") as CustomerSection;
                if (CommonFunction.CheckInterView(cs.LoadSettings, userIP, Clientheader, cell, ref errMsg))
                {
                    ReceiveMessageListEnty CE = JsonHelper.JsonToObject<ReceiveMessageListEnty>(cell);
                    if (!CheckCellSn(CE))
                    {
                        rt.ResultMessage = "ReceiveCellError";
                    }
                    else
                    {
                        ResultMessageListEnty rmle = new ResultMessageListEnty();
                        rmle.CellList = new List<ResultMessageEnty>();
                        foreach (ReceiveMessageEnty rme in CE.CellSnList)
                        {
                            string batch = rme.CellSn.Substring(0, 7);
                            string year = batch.Substring(2, 2);
                            if (rme.CellSn.Length == 24)
                            {
                                batch = rme.CellSn.Substring(5, 3) + rme.CellSn.Substring(14, 4);
                                year = (11 + ConstClass.YearList.IndexOf(batch.Substring(3, 1))).ToString();
                            }
                            string serverDb = string.Format("TB_BEFORE_GradeData_20{0}", year);
                            SqlConnection con = SqlHelper.GetConnection("conn3");
                            string sqlStr = string.Format("select Tf_CellSn CellSn,JG_HZKK.FN_GetStatus(Tf_Pick) Tag, Tf_Pick Pick" +
                                            " from {0} with(nolock) where tf_BatchID='{1}' and tf_Cellsn='{2}'",
                                             serverDb, batch, rme.CellSn);
                            DataSet ds = SqlHelper.ExecuteDataset(con, CommandType.Text, sqlStr);
                            rmle.CellList.Add(TransResult(ds.Tables[0]));
                        }
                        rt.ResultData = rmle;
                        rt.ResultCode = 1;
                        rt.ResultMessage = null;
                    }
                }
            }
            catch (Exception E)
            {
                errMsg = string.Format("GetCellDataBySn:[{0}]", E.Message);
            }


            rt.ResultMessage = errMsg; 
            rtMsg = JsonHelper.ObjectToJson(rt); 
            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "H-->J", rtMsg));

            //czw 20200522
            CommonFunction.LogSave(LogList, Clientheader,"获取电池信息日志","化成");
            return rtMsg;
        }



        public ResultMessagePKEnty TransResultPK(DataTable dt)
        {
            ResultMessagePKEnty rce = new ResultMessagePKEnty();
            foreach (DataRow dr in dt.Rows)
            {
                rce.TrayID = dr["TrayID"].ToString();
                rce.BatchID = dr["BatchID"].ToString();
                rce.CellSn = dr["CellSn"].ToString();
                rce.ChannelNo = dr["ChannelNo"].ToString();
                rce.OCV3 = dr["OCV3"].ToString();
                rce.IR3 = dr["IR3"].ToString();
                rce.OCV4 = dr["OCV4"].ToString();
                rce.IR4 = dr["IR4"].ToString();
                rce.Capacity = dr["Capacity"].ToString();
                rce.Capacity6 = dr["Capacity6"].ToString();
                rce.Capacity8 = dr["Capacity8"].ToString();
                rce.Capacity10 = dr["Capacity10"].ToString();
                rce.Voltage29 = dr["Voltage29"].ToString();
                rce.Voltage30 = dr["Voltage30"].ToString();
                rce.KVal = dr["KVal"].ToString();
                rce.CCP = dr["CCP"].ToString();
                rce.Capacity1 = dr["Capacity1"].ToString();
                rce.Capacity2 = dr["Capacity2"].ToString();
            }
            return rce;
        }
        [WebMethod(EnableSession = false)]
        [SoapHeader("Clientheader")]
        public string GetCellDataBySnPK(string cell)
        {
            string userIP = HttpContext.Current.Request.UserHostAddress;
            string guid = DateTime.Now.ToString("ffffffddMMyyyyHHmmss");
            List<LogEnty> LogList = new List<LogEnty>();
            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "J--H", cell));
            string rtMsg = "";
            string errMsg = "";
            ReturnMessageEnty<ResultMessagePKEnty> rt = new ReturnMessageEnty<ResultMessagePKEnty>();
            rt.ResultCode = 0;
            rt.ResultMessage = "获取数据失败";
            rt.ResultData = null;
            try
            {
                CustomerSection cs = ConfigurationManager.GetSection("ClientLists") as CustomerSection;
                if (CommonFunction.CheckInterView(cs.LoadSettings, userIP, Clientheader, cell, ref errMsg))
                {
                    string selectField = cs.SelectFields.Settings["selectByCell"];
                    ReceiveMessagePKEnty CE = JsonHelper.JsonToObject<ReceiveMessagePKEnty>(cell);
                    if (Regex.IsMatch(CE.CellSn, @"^[A-Z]{2}\d{2}[A-Z]\d{2}[A-Z]\d{5}$") ||
                        Regex.IsMatch(CE.CellSn, @"^[A-Z0-9]{3}C[A-GZ]\d{1}[A-Z0-9]{2}[A-Z0-9]{6}[1-9A-HJ-NPR-TV-Y][1-9A-C][0-9A-HJ-NPR-TV-Y]\d{7}$"))
                    {
                        string batch = CE.CellSn.Substring(0, 7);
                        string year = batch.Substring(2, 2);
                        if (CE.CellSn.Length == 24)
                        {
                            batch = CE.CellSn.Substring(5, 3) + CE.CellSn.Substring(14, 4);
                            year = (11 + ConstClass.YearList.IndexOf(batch.Substring(3, 1))).ToString();
                        }
                        string serverDb = string.Format("TB_After_GradeData_20{0}", year);
                        SqlConnection con = SqlHelper.GetConnection("conn3");
                        string sqlStr = string.Format("select tf_TrayID TrayID,tf_BatchID BatchID,tf_Cellsn CellSn,tf_ChannelNo ChannelNo {0}" +
                                        " from {1} with(nolock) where tf_BatchID='{2}' and tf_Cellsn='{3}'",
                                        selectField, serverDb, batch, CE.CellSn);
                        DataSet ds = SqlHelper.ExecuteDataset(con, CommandType.Text, sqlStr);
                        rt.ResultData = TransResultPK(ds.Tables[0]);
                        rt.ResultCode = 1;
                        rt.ResultMessage = null;
                    }
                    else
                    {
                        errMsg = "ReceiveCellError";
                    }
                }
            }
            catch (Exception E)
            {
                errMsg = string.Format("GetCellDataBySn:[{0}]", E.Message);
            }
            rt.ResultMessage = errMsg;
            rtMsg = JsonHelper.ObjectToJson(rt);
            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "H--J", rtMsg));
            //GetCellDataBySnLog lh = new GetCellDataBySnLog("GetCellDataBySn", "Pack电芯查询");
            //lh.CreateLogXml(LogList, null);
            CommonFunction.LogSave(LogList, Clientheader, "Pack取电池信息日志", "OCV4");
            return rtMsg;
        }

    }
}
