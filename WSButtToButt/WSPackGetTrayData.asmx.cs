using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Web.Services.Protocols;
using System.Data;
using System.Data.SqlClient;
using CommonLibrary;
using WSButtToButt.Log;

namespace WSButtToButt
{
    public class ReceivePackEnty
    {
        public string TrayCode { get; set; }
    }
    public class ResultPackEnty
    {
        public string TrayID { get; set; }
        public string BatchID { get; set; }
        public List<ResultPackCellEnty> PackData { get; set; }
    }
    public class ResultPackCellEnty
    {
        public string CellSn { get; set; }
        public string ChannelNo { get; set; }
        public string Status { get; set; }
        public string OCV3 { get; set; }
        public string IR3 { get; set; }
        public string OCV4 { get; set; }
        public string IR4 { get; set; }
        public string Capacity { get; set; }
    }
    /// <summary>
    /// WSPackGetTrayData 的摘要说明
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // 若要允许使用 ASP.NET AJAX 从脚本中调用此 Web 服务，请取消注释以下行。 
    // [System.Web.Script.Services.ScriptService]
    public class WSPackGetTrayData : System.Web.Services.WebService
    {
        public ResultPackEnty TransResult(DataTable dt)
        {
            ResultPackEnty rce = new ResultPackEnty();
            rce.PackData = new List<ResultPackCellEnty>();
            foreach (DataRow dr in dt.Rows)
            {
                rce.TrayID = dr["ContainerCode"].ToString();
                rce.BatchID = dr["BatchNo"].ToString();
                ResultPackCellEnty rjce = new ResultPackCellEnty();
                rjce.CellSn = dr["SerialNumber"].ToString();
                rjce.ChannelNo = dr["ChannelNo"].ToString();
                rjce.Status = dr["Status"].ToString();
                rjce.OCV3 = dr["OCV3"].ToString();
                rjce.IR3 = dr["IR3"].ToString();
                rjce.OCV4 = dr["OCV4"].ToString();
                rjce.IR4 = dr["IR4"].ToString();
                rjce.Capacity = dr["Capacity"].ToString();
                rce.PackData.Add(rjce);
            }
            return rce;
        }
        public PackSoapHeader Clientheader;
        [WebMethod(EnableSession = false)]
        [SoapHeader("Clientheader")]
        public string GetCellDataByTrayCode(string Tray)
        {
            string userIP = HttpContext.Current.Request.UserHostAddress;
            string guid = DateTime.Now.ToString("ffffffddMMyyyyHHmmss");
            List<LogEnty> LogList = new List<LogEnty>();
            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "J-->H", Tray));
            string rtMsg = "";
            string errMsg = "";
            ReturnMessageEnty<ResultPackEnty> rt = new ReturnMessageEnty<ResultPackEnty>();
            rt.ResultCode = 0;
            rt.ResultMessage = "获取数据失败";
            rt.ResultData = null;
            try
            {
                CustomerSection cs = ConfigurationManager.GetSection("ClientLists") as CustomerSection;
                if (CommonFunction.CheckInterView(cs.LoadSettings, userIP, Clientheader, Tray, ref errMsg))
                {
                    string selectField = cs.SelectFields.Settings["selectByTray"];
                    ReceivePackEnty CE = JsonHelper.JsonToObject<ReceivePackEnty>(Tray);
                    //if (Regex.IsMatch(CE.TrayCode, @"^TP\d{7}$")) czw 20200819
                    if (Regex.IsMatch(CE.TrayCode, @"^TP\d{8}$"))
                    {
                        SqlConnection con = SqlHelper.GetConnection("conn3");
                        string sqlStr = string.Format("select ContainerCode,BatchNo,SerialNumber,ChannelNo {0} " +
                            "from V_JXS where ContainerCode='{1}' order by ChannelNo asc", selectField,CE.TrayCode);
                        DataSet ds = SqlHelper.ExecuteDataset(con, CommandType.Text, sqlStr);
                        rt.ResultData = TransResult(ds.Tables[0]);
                        rt.ResultCode = 1;
                        rt.ResultMessage = null;
                    }
                    else
                    {
                        errMsg = "ReceiveTrayCodeError";
                    }
                }
            }
            catch (Exception E)
            {
                errMsg = string.Format("GetCellDataByTrayCode:[{0}]", E.Message);
            }
            rt.ResultMessage = errMsg;
            rtMsg = JsonHelper.ObjectToJson(rt);
            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "H-->J", rtMsg));
            //GetCellDataByTrayCodeLog lh = new GetCellDataByTrayCodeLog("GetCellDataByTrayCode", "GetCellDataByTrayCode");
            //lh.CreateLogXml(LogList, null);

            //czw 20200522
            CommonFunction.LogSave(LogList, Clientheader, "托盘信息日志");

            return rtMsg;
        }
    }
}
