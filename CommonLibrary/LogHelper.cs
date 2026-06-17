using System;
using System.IO;
using System.Collections.Generic;

namespace CommonLibrary
{
    /// <summary>
    /// Class1 的摘要说明
    /// </summary>
    public abstract class LogHelper
    {
        private string ClassName = "GetCellDataBySn";
        private string FileNameBe = "Pack2Jee";
        public LogHelper(string _className, string _fileNameBe)
        {
            FileNameBe = _fileNameBe;
            ClassName = _className;
        }
        private string StrStartupPath
        {
            get { return AppDomain.CurrentDomain.BaseDirectory; }
        }
        private string FileName
        {
            get
            {
                return StrStartupPath + string.Format("Logs\\{0}\\{1}\\{2}", ClassName, DateTime.Now.Year, DateTime.Now.Month) +
                    @"\"+ FileNameBe + DateTime.Now.ToString("yyyyMMdd") + ".log";
            }
        }
        public virtual void CreateLogXml(List<LogEnty> _list, object ob)
        {
            lock (ob)
            {
                SerializationHelper sh = new SerializationHelper();
                LogEntyList lel = new LogEntyList();
                if(File.Exists(FileName))
                    lel =sh.GetFromFileXML<LogEntyList>(FileName);
                lel.LogList.AddRange(_list);
                sh.SaveToFileXML<LogEntyList>(FileName, lel);
            }
        }
        public virtual void CreateLog(List<LogEnty> _list,object ob)
        {
            lock (ob)
            {
                var fileLocation = StrStartupPath + string.Format("Logs\\{0}\\{1}\\{2}", ClassName, DateTime.Now.Year, DateTime.Now.Month);
                if (!Directory.Exists(fileLocation))
                {
                    Directory.CreateDirectory(fileLocation);
                }
                using (StreamWriter myWriter = new StreamWriter(FileName, true))
                {
                    try
                    {
                        foreach (LogEnty le in _list)
                        {
                            myWriter.WriteLine(string.Format("{0}\t{1}\t{2}\t{3}\t{4}", le.CreateTime, le.IP, le.Guid, le.Direction, le.Message));
                        }
                    }
                    finally
                    {
                        myWriter.Close();
                    }
                }
            }
        }
    }
}
