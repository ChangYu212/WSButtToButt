using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CommonLibrary
{
    public class ReturnMessageEnty<T>
    {
        public int ResultCode { get; set; }
        public string ResultMessage { get; set; }
        public T ResultData { get; set; }
    }
    [XmlRoot("ROOT")]
    public class LogEntyList
    {
        [XmlArray("LOGLIST"),XmlArrayItem("LOG")]
        public List<LogEnty> LogList { get; set; }
        public LogEntyList()
        {
            LogList = new List<LogEnty>();
        }
    }
    public class LogEnty
    {
        public LogEnty(string _createTime,string _guid,string _ip,string _direction,string _message)
        {
            CreateTime = _createTime;
            Guid = _guid;
            IP = _ip;
            Direction = _direction;
            Message = _message;
        }
        public LogEnty()
        { }
        [XmlElement("CREATETIME")]
        public string CreateTime { get; set; }
        [XmlAttribute("GUID")]
        public string Guid { get; set; }
        [XmlAttribute("IP")]
        public string IP { get; set; }
        [XmlAttribute("DIRECTION")]
        public string Direction { get; set; }
        [XmlElement("MESSAGE")]
        public string Message { get; set; }
    }

}
