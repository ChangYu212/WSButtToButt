using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace WSButtToButt
{
    /// <summary>
    /// WSCommon 的摘要说明
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // 若要允许使用 ASP.NET AJAX 从脚本中调用此 Web 服务，请取消注释以下行。 
    // [System.Web.Script.Services.ScriptService]
    public class WSCommon : System.Web.Services.WebService
    {

        [WebMethod]
        public string CalibrateServerTime()
        {
            DateTime dt = DateTime.Now;
            string rt = dt.ToString("yyyy-MM-dd HH:mm:ss");
            return rt;
        }
        [WebMethod]
        public string GetVersion(string v)
        {
            string rt = ConstClass.ButVersion;
            return rt+v;
        }
    }
}
