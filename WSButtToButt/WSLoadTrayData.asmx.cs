using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Configuration;
using System.Text.RegularExpressions;
using CommonLibrary;
using WSButtToButt.Log;

namespace WSButtToButt
{
    public class CellEnty
    {
        public string CellSn { get; set; }
        public int Channel { get; set; }
    }
    public class ReceiveTrayMessageEnty
    {
        public string TrayCode { get; set; }
        public int LoadNum { get; set; }
        public List<CellEnty> CellList { get; set; }
    }
    public class ResultTrayMessageEnty
    {
        public string TrayID { get; set; }
        public string ExecuteMessage { get; set; }
    }
    /// <summary>
    /// WSLoadTrayData 的摘要说明
    /// 装载托盘到服务器
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // 若要允许使用 ASP.NET AJAX 从脚本中调用此 Web 服务，请取消注释以下行。 
    // [System.Web.Script.Services.ScriptService]
    public class WSLoadTrayData : System.Web.Services.WebService
    {
        public ResultTrayMessageEnty TransResult(string _trayID,string _msg)
        {
            ResultTrayMessageEnty rce = new ResultTrayMessageEnty();
            rce.TrayID = _trayID;
            rce.ExecuteMessage = _msg;
            return rce;
        }

        /// <summary>
        /// 检测托盘编码
        /// </summary>
        /// <param name="loadType"></param>
        /// <param name="_trayCode"></param>
        /// <param name="_msg"></param>
        /// <returns></returns>
        public bool CheckTrayCode(int loadType,string _trayCode,ref string _msg)
        {
            bool bl = false;
            string regCode = "";
            if (loadType == 5)
                regCode = @"^TP102\d{5}$";//@"^(30|42)TP\d{7}$" czw 20200818
            if (loadType == 4)
                regCode = @"^TP101\d{5}$";//@"^(30|42)TP5\d{6}$" czw 20200818
            _msg = "";
            if (Regex.IsMatch(_trayCode, regCode))
                bl = true;
            else
                _msg = "托盘验证失败";
            return bl;
        }

        /// <summary>
        /// 检测电池编码
        /// </summary>
        /// <param name="_ce"></param>
        /// <param name="_msg"></param>
        /// <returns></returns>
        public bool CheckCellCode(ReceiveTrayMessageEnty _ce, ref string _msg)
        {
            bool bl = true;
            _msg = "";
            string regCell = "电芯验证失败";
            foreach (CellEnty ce in _ce.CellList)
            {
                if (ce.CellSn.Length == 13)
                {
                    if (String.IsNullOrWhiteSpace(ce.CellSn) ||
                        !Regex.IsMatch(ce.CellSn, @"^[A-Z]{2}\d{2}[A-L]\d{2}[A-Z]\d{5}$"))
                    {
                        regCell = regCell + string.Format(",{0}", ce.Channel);
                        bl = false;
                    }
                }
                else if (ce.CellSn.Length == 24)
                {
                    if (String.IsNullOrWhiteSpace(ce.CellSn) ||
                        //czw 20200819 电池芯号判断
                        !Regex.IsMatch(ce.CellSn, @"^[A-Z0-9]{3}C[A-GZ]\d{3}[A-Z0-9]{6}[1-9A-HJ-NPR-TV-Y][1-9A-Z][0-9A-HJ-NPR-TV-Y]\d{7}$"))//CB\d{3}[A-Z0-9]{6}[1-9A-Z]{3}[0-9A-HJ-NPR-TV-Y]\d{7}
                    //!Regex.IsMatch(ce.CellSn, @"^[A-Z0-9]{3}C[A-GZ]\d{1}[A-Z0-9]{2}[A-Z0-9]{4}CD[1-9A-HJ-NPR-TV-Y][1-9A-C][0-9A-HJ-NPR-TV-Y]\d{7}$"))

                    {
                        regCell = regCell + string.Format(",{0}", ce.Channel);
                        bl = false;
                    }
                }
                else
                {
                    regCell = regCell + string.Format(",{0}", ce.Channel);
                    bl = false;
                }
            }
            if (!bl)
            {
                _msg = regCell;
            }
            return bl;
        }

        /// <summary>
        /// 检测批次号
        /// </summary>
        /// <param name="_ce"></param>
        /// <param name="_msg"></param>
        /// <returns></returns>
        public bool CheckCellCodeBatch(ReceiveTrayMessageEnty _ce, ref string _msg)
        {
            bool bl = true;
            _msg = "";
            string batch = "";
            string preBatch = "";
            string regCell = "托盘内存在不同批次的电芯";
            foreach (CellEnty ce in _ce.CellList)
            {
                if (!String.IsNullOrWhiteSpace(ce.CellSn))
                {
                    batch= ce.CellSn.Substring(0, 7);
                    if (ce.CellSn.Length == 24) {
                        batch = ce.CellSn.Substring(5, 3) + ce.CellSn.Substring(14, 4);
                    }
                    if (preBatch.Equals(""))
                    {
                        preBatch = batch;
                    }
                    if (!batch.Equals(preBatch))
                    {
                        regCell = regCell + string.Format(",{0}", ce.Channel);
                        bl = false;
                    }
                }
            }
            if (!bl)
            {
                _msg = regCell;
            }
            return bl;
        }

        /// <summary>
        /// 检测电池的年份
        /// </summary>
        /// <param name="_ce"></param>
        /// <param name="_msg"></param>
        /// <returns></returns>
        public bool CheckCellCodeYear(ReceiveTrayMessageEnty _ce, ref string _msg)
        {
            bool bl = true;
            _msg = "";
            string year = "";
            string preYear = "";
            string regCell = "托盘内存在不同年份的电芯";
            foreach (CellEnty ce in _ce.CellList)
            {
                if (!String.IsNullOrWhiteSpace(ce.CellSn))
                {
                    year = ce.CellSn.Substring(14, 1);
                    if (preYear.Equals(""))
                    {
                        preYear = year;
                    }
                    if (!year.Equals(preYear))
                    {
                        regCell = regCell + string.Format(",{0}", ce.Channel);
                        bl = false;
                    }
                }
            }
            if (!bl)
            {
                _msg = regCell;
            }
            return bl;
        }

        /// <summary>
        /// 检测电池个数
        /// </summary>
        /// <param name="loadType"></param>
        /// <param name="_ce"></param>
        /// <param name="_msg"></param>
        /// <returns></returns>
        public bool CheckCellCodeNum(int loadType,ReceiveTrayMessageEnty _ce, ref string _msg)
        {
            bool bl = false;
            _msg = "";
            int num = 0;
            int trayNum = 0;
            if (loadType == 5)
                trayNum = ConstClass.TrayCellNumFR;
            if (loadType == 4)
                trayNum = ConstClass.TrayCellNumHC;
            string regCell = "电池数量不匹配";
            foreach (CellEnty ce in _ce.CellList)
            {
                if (!String.IsNullOrWhiteSpace(ce.CellSn))
                {
                    num = num + 1; 
                }
            }
            if (num>0 && num< trayNum+1)
            {
                regCell = "";
                bl = true;
            }
            _msg = regCell;
            return bl;
        }

        /// <summary>
        /// 检测托盘中重复电芯码
        /// </summary>
        /// <param name="_ce"></param>
        /// <param name="_msg"></param>
        /// <returns></returns>
        public bool CheckCellCodeSame(ReceiveTrayMessageEnty _ce, ref string _msg)
        {
            bool bl = true;
            _msg = "";
            string regCell = "托盘内电池条码重复";
            HashSet<int> hSet = new HashSet<int>();
            foreach (CellEnty ce in _ce.CellList)
            {
                
                if (!String.IsNullOrWhiteSpace(ce.CellSn) && !hSet.Contains(ce.Channel))
                {
                    for ( int i = 0 ; i < _ce.CellList.Count; i = i+1 )
                    {
                        if (!String.IsNullOrWhiteSpace(_ce.CellList[i].CellSn))
                        {
                            if (ce.CellSn.Equals(_ce.CellList[i].CellSn) && ce.Channel!= _ce.CellList[i].Channel)
                            {
                                regCell = regCell + string.Format(",{0}-{1}", ce.Channel, _ce.CellList[i].Channel);
                                hSet.Add(ce.Channel);
                                hSet.Add(_ce.CellList[i].Channel);
                                bl = false;
                            }
                        }
                    }
                }
            }
            if (!bl)
            {
                _msg = regCell;
            }
            return bl;
        }

        /// <summary>
        /// 信息验证
        /// </summary>
        /// <param name="loadType"></param>
        /// <param name="_ce"></param>
        /// <param name="_msg"></param>
        /// <returns></returns>
        public bool CheckTrayInfo(int loadType,ReceiveTrayMessageEnty _ce,out string _msg)
        {
            bool bl = false;
            _msg = "";
            if (CheckTrayCode(loadType,_ce.TrayCode, ref _msg) &&
               CheckCellCodeNum(loadType,_ce, ref _msg) &&
               CheckCellCode(_ce, ref _msg) &&
               //CheckCellCodeBatch(_ce, ref _msg) &&
               CheckCellCodeYear(_ce, ref _msg)&&
               CheckCellCodeSame(_ce, ref _msg))
            {
                bl = true;
            }
            return bl;
        }

        /// <summary>
        /// 获取上传字符串
        /// </summary>
        /// <param name="_ce"></param>
        /// <param name="_msg"></param>
        /// <param name="_dataMsg"></param>
        /// <returns></returns>
        public bool GetInfoForUpload(ReceiveTrayMessageEnty _ce, ref string _msg,ref string _dataMsg)
        {
            bool bl = false;
            try
            {
                _msg = "";
                _dataMsg = "<D>"; 
                foreach (CellEnty ce in _ce.CellList)
                {
                    if (!String.IsNullOrWhiteSpace(ce.CellSn))
                    {
                        string sBatch = ce.CellSn.Substring(0, 7);
                        if (ce.CellSn.Length == 24)
                        {
                            sBatch = ce.CellSn.Substring(5, 3)+ ce.CellSn.Substring(14, 4);
                        }
                        _dataMsg = _dataMsg + string.Format("<I><T>{0}</T><B>{1}</B><S>{2}</S><C>{3}</C></I>",
                            _ce.TrayCode, sBatch, ce.CellSn, ce.Channel);
                    }
                }
                _dataMsg = _dataMsg+"</D>";
                bl = true;
            }
            catch (Exception E)
            {
                _msg = string.Format("GetInfoForUpload:{0}", E.Message);
            }
            return bl;
        }
        public void WriteLog(int loadType, List<LogEnty> _List)
        {
            if (loadType == 5)
            {
                LoadTrayDataFRLog lh = new LoadTrayDataFRLog("LoadTrayDataFR", "LoadTrayDataFR");
                lh.CreateLogXml(_List,null);
            }
            if (loadType == 4)
            {
                LoadTrayDataHCLog lh1 = new LoadTrayDataHCLog("LoadTrayDataHC", "LoadTrayDataHC");
                lh1.CreateLogXml(_List,null);
            }
        }
        public string LoadTrayData(string userIP,string Tray,int loadType)
        {
            string rtMsg = "";
            string errMsg = "";
            ReturnMessageEnty<ResultTrayMessageEnty> rt = new ReturnMessageEnty<ResultTrayMessageEnty>();
            rt.ResultCode = 0;
            rt.ResultMessage = "获取数据失败";
            rt.ResultData = null;
            string guid = DateTime.Now.ToString("ffffffddMMyyyyHHmmss");
            List<LogEnty> LogList = new List<LogEnty>();
            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "J-->H", Tray));
            try
            {
                LoadSettingsCollection lsc = (ConfigurationManager.GetSection("ClientLists") as CustomerSection).LoadSettings;
                if (CommonFunction.CheckInterView(lsc,userIP, Clientheader, Tray, ref errMsg))
                {
                    ReceiveTrayMessageEnty CE = JsonHelper.JsonToObject<ReceiveTrayMessageEnty>(Tray);
                    if (CheckTrayInfo(loadType, CE, out errMsg))
                    {
                        string dataMsg = "";
                        if (GetInfoForUpload(CE, ref errMsg, ref dataMsg))
                        {
                            SqlConnection con = SqlHelper.GetConnection("conn3");
                            SqlParameter[] param = new SqlParameter[] {
                                    new SqlParameter("@Datas",dataMsg),
                                    new SqlParameter("@TYPE",loadType),
                                    new SqlParameter("@LoadNum",CE.LoadNum),
                                    new SqlParameter("@rt",SqlDbType.VarChar,500)
                                };
                            param[3].Direction = ParameterDirection.Output;
                            if (CE.LoadNum == 1 || CE.LoadNum == 2)
                            {
                                SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "PRO_INSERTTRAY", param);
                            }
                            if (CE.LoadNum == 3)
                            {
                                SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "PRO_INSERTTRAYTEST", param);
                            }
                            string execStr = (string)param[3].Value;
                            if (execStr == "Complete")
                            {
                                errMsg = null;
                                rt.ResultCode = 1;
                                rt.ResultData = TransResult(CE.TrayCode, (string)param[3].Value);
                            }
                            else
                            {
                                errMsg = execStr;
                            }
                        }
                    }
                }
            }
            catch (Exception E)
            {
                errMsg = string.Format("LoadTrayDataFR:[{0}]", E.Message);
            }
            rt.ResultMessage = errMsg;
            rtMsg = JsonHelper.ObjectToJson(rt);
            LogList.Add(new LogEnty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), guid, userIP, "H-->J", rtMsg));
            //WriteLog(loadType, LogList);

            //czw 20200522
            string interfaceName = "装载日志";
            string datatype = "";
            if (loadType == 5)
            {
                datatype = "分容";
            }
            else if (loadType == 4)
            {
                datatype = "化成";
            }
            CommonFunction.LogSave(LogList, Clientheader, interfaceName,datatype);


            return rtMsg;
        }
        public PackSoapHeader Clientheader;

        /// <summary>
        /// 分容装盘
        /// </summary>
        /// <param name="Tray"></param>
        /// <returns></returns>
        [WebMethod(EnableSession = false)]
        [SoapHeader("Clientheader")]
        public string LoadTrayDataFR(string Tray)
        {
            string userIP = HttpContext.Current.Request.UserHostAddress;
            return LoadTrayData(userIP,Tray,5);
        }

        /// <summary>
        /// 化成装盘
        /// </summary>
        /// <param name="Tray"></param>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        [SoapHeader("Clientheader")]
        public string LoadTrayDataHC(string Tray)
        {
            string userIP = HttpContext.Current.Request.UserHostAddress;
            return LoadTrayData(userIP, Tray, 4);
        }
    }
}
