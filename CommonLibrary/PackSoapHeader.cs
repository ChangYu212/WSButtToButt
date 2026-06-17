using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Services.Protocols;

namespace CommonLibrary
{
    public class PackSoapHeader : SoapHeader
    {
        public string UserName;
        public string PassWord;
    }
}
