using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CommonLibrary
{
    [Serializable]
    public class LogList
    {
        private List<LogEnty> plist = new List<LogEnty>();

        [XmlElement]
        public List<LogEnty> lelist
        {
            get
            {
                return plist;
            }

            set
            {
                plist = value;
            }
        }
    }
}
