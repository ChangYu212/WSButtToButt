using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Configuration;
using CommonLibrary;
using WSButtToButt.Log;

namespace WSButtToButt
{
    public class ReceiveTrayInOutBox
    {
        public string Position { get; set; }
        public int DataType { get; set; }
        public int InOutType { get; set; }
        public string TrayCode { get; set; }
    }
    /// <summary>
    /// WSTrayInOutBox 的摘要说明
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // 若要允许使用 ASP.NET AJAX 从脚本中调用此 Web 服务，请取消注释以下行。 
    // [System.Web.Script.Services.ScriptService]
    //[SoapRpcService(RoutingStyle = SoapServiceRoutingStyle.SoapAction)]
    public class WSTrayInOutBox : System.Web.Services.WebService
    {
        public ResultTrayMessageEnty TransResult(string _trayID, string _msg)
        {
            ResultTrayMessageEnty rce = new ResultTrayMessageEnty();
            rce.TrayID = _trayID;
            rce.ExecuteMessage = _msg;
            return rce;
        }
        public bool CheckInMsg(ReceiveTrayInOutBox _CE, ref string _msg)
        {
            bool bl = true;
            //if (!Regex.IsMatch(_CE.TrayCode, @"^\d{2}TP\d{7}$")) czw 20200818
            if (!Regex.IsMatch(_CE.TrayCode, @"^TP\d{8}$"))
            {
                _msg = "ReceiveTrayCodeError";
                bl = false;
            }
            if (!Regex.IsMatch(_CE.Position, @"^\d{2}-\d{2}-\d{2}$"))
            {
                _msg = "ReceivePositionError";
                bl = false;
            }
            if (_CE.DataType != 1 && _CE.DataType != 2)
            {
                _msg = "ReceiveDataTypeError";
                bl = false;
            }
            if (_CE.InOutType != 1 && _CE.InOutType != 2)
            {
                _msg = "ReceiveInOutTypeError";
                bl = false;
            }
            return bl;
        }
        public PackSoapHeader Clientheader;

        /// <summary>
        /// 托盘出入库接口
        /// </summary>
        /// <param name="Tray"></param>
        /// <returns></returns>
        [WebMethod(EnableSession = false)]
        [SoapHeader("Clientheader")]
        public string TrayInOutBox(string Tray)
        {
            string rev = Tray;
            string position = "";//czw 20200524
            int datatype = 0;//czw 20200524
            string userIP = HttpContext.Current.Request.UserHostAddress;
            string guid = DateTime.Now.ToString("ffffffddMMyyyyHHmmss");
            List<LogEnty> LogList = new List<LogEnty>();
            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "J-->H", rev));
            string rtMsg = "";
            string errMsg = "";
            ReturnMessageEnty<ResultTrayMessageEnty> rt = new ReturnMessageEnty<ResultTrayMessageEnty>();
            rt.ResultCode = 0;
            rt.ResultMessage = "接收数据失败";
            rt.ResultData = null;
            try
            {
                CustomerSection cs = ConfigurationManager.GetSection("ClientLists") as CustomerSection;
                if (CommonFunction.CheckInterView(cs.LoadSettings, userIP, Clientheader, rev, ref errMsg))
                {
                    ReceiveTrayInOutBox CE = JsonHelper.JsonToObject<ReceiveTrayInOutBox>(rev);
                    position = CE.Position;
                    datatype = CE.DataType;
                    if (CheckInMsg(CE,ref errMsg))
                    {
                        SqlConnection con = SqlHelper.GetConnection("conn3");
                        string sqlStr = string.Format("insert into Tb_FormingData values({0},{1},{2},{3},{4},'{5}',GETDATE(),0) "
                            , CE.DataType,
                            CE.InOutType,
                            CE.Position.Substring(0, 2),
                            CE.Position.Substring(3, 2),
                            CE.Position.Substring(6, 2),
                            CE.TrayCode);
                        if (SqlHelper.ExecuteNonQuery(con, CommandType.Text, sqlStr) > 0)
                        {
                            rt.ResultData = TransResult(CE.TrayCode,"Complete");
                            rt.ResultCode = 1;
                            rt.ResultMessage = null;
                        }
                    }
                }
            }
            catch (Exception E)
            {
                errMsg = string.Format("TrayInOutBox:[{0}]", E.Message);
            }
            rt.ResultMessage = errMsg;
            rtMsg = JsonHelper.ObjectToJson(rt);
            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "H-->J", rtMsg));
            //GetCellDataByTrayCodeLog lh = new GetCellDataByTrayCodeLog("TrayInOutBox", "TrayInOutBox");
            //lh.CreateLogXml(LogList, null);

            //czw 20200522
            string type = "";
            if (datatype== 1)
            {
                type = "化成";
            }
            else if (datatype == 2)
            {
                type = "分容";
            }
            CommonFunction.LogSave(LogList, Clientheader,"托盘出入库日志", type, position);

            return rtMsg;
        }
    }
}
