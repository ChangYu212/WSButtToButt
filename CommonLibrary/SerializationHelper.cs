using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Soap;
using System.Xml.Serialization;

namespace CommonLibrary
{
    public class SerializationHelper
    {
        [DllImport("kernel32.dll")]
        public static extern IntPtr _lopen(string lpPathName, int iReadWrite);

        [DllImport("kernel32.dll")]
        public static extern bool CloseHandle(IntPtr hObject);
        /// <summary>
        /// 文件是否被占用
        /// </summary>
        /// <param name="fileName">路径</param>
        /// <returns></returns>
        public static bool FileInUse(string fileName)
        {
            bool bl = false;
            IntPtr vHandle = _lopen(fileName, 2 | 0x40);
            if (vHandle == new IntPtr(-1))
            {
                bl = true;
            }
            CloseHandle(vHandle);
            return bl;
        }
        #region BinaryFormatter文件的读写
        //必须为每一个要序列化的的类和其关联的类加上[Serializable] 特性
        //对类中不需要序列化的成员可以使用[NonSerialized]特性,能序列化类的所有成员
        //每个类型完全限定名称
        //
        /// <summary>
        /// 保存实体到文件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_fileName">路径</param>
        /// <param name="_obj">实体</param>
        /// <returns></returns>
        public bool SaveToFileBinary<T>(string _fileName, T _obj)
        {
            bool b = false;
            FileStream fileStream = null;
            try
            {
                string _Directory = Path.GetDirectoryName(_fileName);
                if (!Directory.Exists(_Directory))
                    Directory.CreateDirectory(_Directory);
                fileStream = new FileStream(_fileName, FileMode.Create);
                BinaryFormatter binFormat = new BinaryFormatter();
                binFormat.Serialize(fileStream, _obj);
                b = true;
            }
            catch (Exception E)
            {

            }
            finally
            {
                if (fileStream != null)
                    fileStream.Close();
            }
            return b;
        }
        /// <summary>
        /// 从文件读取实体
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_fileName">路径</param>
        /// <returns></returns>
        public T GetFromFileBinary<T>(string _fileName)
        {
            T rt = default(T);
            FileStream fileStream = null;
            try
            {
                if (File.Exists(_fileName) && !FileInUse(_fileName))
                {
                    fileStream = new FileStream(_fileName,
                        FileMode.Open, FileAccess.Read, FileShare.Read);
                    BinaryFormatter binFormat = new BinaryFormatter();
                    fileStream.Position = 0;
                    rt = (T)binFormat.Deserialize(fileStream);
                }
            }
            catch (Exception E)
            {

            }
            finally
            {
                if (fileStream != null)
                    fileStream.Close();
            }
            return rt;
        }
        /// <summary>
        /// 保存实体列表到文件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_fileName">路径</param>
        /// <param name="_obj">实体列表</param>
        /// <returns></returns>
        public bool SaveToFileBinary<T>(string _fileName, IList<T> _obj)
        {
            bool b = false;
            FileStream fileStream = null;
            try
            {
                string _Directory = Path.GetDirectoryName(_fileName);
                if (!Directory.Exists(_Directory))
                    Directory.CreateDirectory(_Directory);
                fileStream = new FileStream(_fileName, FileMode.Create);
                BinaryFormatter binFormat = new BinaryFormatter(); 
                binFormat.Serialize(fileStream, _obj);
                b = true;
            }
            catch (Exception E)
            {

            }
            finally
            {
                if (fileStream != null)
                    fileStream.Close();
            }
            return b;
        }
        /// <summary>
        /// 从文件读取实体列表
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_fileName">路径</param>
        /// <returns></returns>
        public IList<T> GetListFromFileBinary<T>(string _fileName)
        {
            IList<T> rt = new List<T>();
            FileStream fileStream = null;
            try
            {
                if (File.Exists(_fileName) && !FileInUse(_fileName))
                {
                    fileStream = new FileStream(_fileName,
                        FileMode.Open, FileAccess.Read, FileShare.Read);
                    BinaryFormatter binFormat = new BinaryFormatter();
                    rt.Clear();
                    fileStream.Position = 0;
                    rt = (List<T>)binFormat.Deserialize(fileStream);
                }
            }
            catch (Exception E)
            {

            }
            finally
            {
                if (fileStream != null)
                    fileStream.Close();
            }
            return rt;
        }
        #endregion

        #region SOAP文件的读写
        //SOAP序列化不能序列化泛型类型
        /// <summary>
        /// 保存实体到文件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_fileName"></param>
        /// <param name="_obj"></param>
        /// <returns></returns>
        public bool SaveToFileSoap<T>(string _fileName,T _obj)
        {
            bool rt = false;
            FileStream fileStream = null;
            try
            {
                if (File.Exists(_fileName) && !FileInUse(_fileName))
                {
                    fileStream = new FileStream(_fileName, FileMode.Create, FileAccess.Write, FileShare.None);
                    SoapFormatter formatter = new SoapFormatter();
                    formatter.Serialize(fileStream, _obj);
                    rt = true;
                }
            }
            catch (Exception E)
            { }
            finally
            {
                if (fileStream != null)
                    fileStream.Close();
            }
            return rt;
        }
        /// <summary>
        /// 从文件读取实体
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_fileName">路径</param>
        /// <returns></returns>
        public T GetFromFileSoap<T>(string _fileName)
        {
            T rt = default(T);
            FileStream fileStream = null;
            try
            {
                if (File.Exists(_fileName) && !FileInUse(_fileName))
                {
                    fileStream = new FileStream(_fileName,
                        FileMode.Open, FileAccess.Read, FileShare.Read);
                    SoapFormatter formatter = new SoapFormatter();
                    fileStream.Position = 0;
                    rt = (T)formatter.Deserialize(fileStream);
                }
            }
            catch (Exception E)
            {

            }
            finally
            {
                if (fileStream != null)
                    fileStream.Close();
            }
            return rt;
        }
        /// <summary>
        /// 保存实体列表到文件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_fileName">路径</param>
        /// <param name="_obj"></param>
        /// <returns></returns>
        public bool SaveToFileSoap<T>(string _fileName, IList<T> _obj)
        {
            bool rt = false;
            FileStream fileStream = null;
            try
            {
                string _Directory = Path.GetDirectoryName(_fileName);
                if (!Directory.Exists(_Directory))
                    Directory.CreateDirectory(_Directory);
                fileStream = new FileStream(_fileName, FileMode.Create, FileAccess.Write, FileShare.None);
                SoapFormatter formatter = new SoapFormatter();
                formatter.Serialize(fileStream, _obj);
                rt = true;
            }
            catch (Exception E)
            { }
            finally
            {
                if (fileStream != null)
                    fileStream.Close();
            }
            return rt;
        }
        /// <summary>
        /// 从文件读取实体列表
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_fileName">路径</param>
        /// <returns></returns>
        public IList<T> GetListFromFileSoap<T>(string _fileName)
        {
            IList<T> rt = new List<T>();
            FileStream fileStream = null;
            try
            {
                if (File.Exists(_fileName) && !FileInUse(_fileName))
                {
                    fileStream = new FileStream(_fileName,
                        FileMode.Open, FileAccess.Read, FileShare.Read);
                    SoapFormatter formatter = new SoapFormatter();
                    rt.Clear();
                    fileStream.Position = 0;
                    rt = (List<T>)formatter.Deserialize(fileStream);
                }
            }
            catch (Exception E)
            {

            }
            finally
            {
                if (fileStream != null)
                    fileStream.Close();
            }
            return rt;
        }
        #endregion

        #region XML文件的读写
        //需要对XML序列化器指定需要序列化对象的类型和其关联的类型
        //XML序列化只能序列化对象的公有属性，不需要对对象增加[Serializable]特性
        /// <summary>
        /// 保存实体到文件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_fileName"></param>
        /// <param name="_obj"></param>
        /// <returns></returns>
        public bool SaveToFileXML<T>(string _fileName, T _obj)
        {
            bool rt = false;
            FileStream fileStream = null;
            try
            {
                string _Directory = Path.GetDirectoryName(_fileName);
                if (!Directory.Exists(_Directory))
                    Directory.CreateDirectory(_Directory);
                fileStream = new FileStream(_fileName, FileMode.Create, FileAccess.Write, FileShare.None);
                XmlSerializer xmlFormat = new XmlSerializer(typeof(T));
                xmlFormat.Serialize(fileStream, _obj);
                rt = true;
            }
            catch (Exception E)
            { }
            finally
            {
                if (fileStream != null)
                    fileStream.Close();
            }
            return rt;
        }
        /// <summary>
        /// 从文件读取实体
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_fileName">路径</param>
        /// <returns></returns>
        public T GetFromFileXML<T>(string _fileName)
        {
            T rt = default(T);
            FileStream fileStream = null;
            try
            {
                if (File.Exists(_fileName) && !FileInUse(_fileName))
                {
                    fileStream = new FileStream(_fileName,
                        FileMode.Open, FileAccess.Read, FileShare.Read);
                    XmlSerializer xmlFormat = new XmlSerializer(typeof(T));
                    fileStream.Position = 0;
                    rt = (T)xmlFormat.Deserialize(fileStream);
                }
            }
            catch (Exception E)
            {

            }
            finally
            {
                if (fileStream != null)
                    fileStream.Close();
            }
            return rt;
        }
        /// <summary>
        /// 保存实体列表到文件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_fileName">路径</param>
        /// <param name="_obj"></param>
        /// <returns></returns>
        public bool SaveToFileXML<T>(string _fileName, List<T> _obj)
        {
            bool rt = false;
            FileStream fileStream = null;
            try
            {
                string _Directory = Path.GetDirectoryName(_fileName);
                if (!Directory.Exists(_Directory))
                    Directory.CreateDirectory(_Directory);
                fileStream = new FileStream(_fileName, FileMode.Append, FileAccess.Write, FileShare.None);
                XmlSerializer xmlFormat = new XmlSerializer(typeof(List<T>));
                xmlFormat.Serialize(fileStream, _obj);
                rt = true;
            }
            catch (Exception E)
            { }
            finally
            {
                if (fileStream != null)
                    fileStream.Close();
            }
            return rt;
        }
        /// <summary>
        /// 从文件读取实体列表
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_fileName">路径</param>
        /// <returns></returns>
        public IList<T> GetListFromFileXML<T>(string _fileName)
        {
            List<T> rt = new List<T>();
            FileStream fileStream = null;
            try
            {
                if (File.Exists(_fileName) && !FileInUse(_fileName))
                {
                    fileStream = new FileStream(_fileName,
                        FileMode.Open, FileAccess.Read, FileShare.Read);
                    XmlSerializer xmlFormat = new XmlSerializer(typeof(List<T>));
                    rt.Clear();
                    fileStream.Position = 0;
                    rt = (List<T>)xmlFormat.Deserialize(fileStream);
                }
            }
            catch (Exception E)
            {

            }
            finally
            {
                if (fileStream != null)
                    fileStream.Close();
            }
            return rt;
        }
        #endregion
    }
}
