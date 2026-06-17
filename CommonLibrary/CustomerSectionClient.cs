using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace CommonLibrary
{
    public sealed class LoadSettingsCollection : ConfigurationElementCollection
    {
        private IDictionary<string, string> settings;
        protected override ConfigurationElement CreateNewElement()
        {
            return new LoadSettingsElement();
        }
        protected override object GetElementKey(ConfigurationElement element)
        {
            LoadSettingsElement ep = (LoadSettingsElement)element;
            return ep.Key;
        }
        protected override string ElementName
        {
            get
            {
                return base.ElementName;
            }
        }
        public IDictionary<string, string> Settings
        {
            get
            {
                if (settings == null)
                {
                    settings = new Dictionary<string, string>();
                    foreach (LoadSettingsElement e in this)
                    {
                        settings.Add(e.Key, e.Value);
                    }
                }
                return settings;
            }
        }
        public string this[string key]
        {
            get
            {
                string isLoad = "";
                if (settings.TryGetValue(key, out isLoad))
                {
                    return isLoad;
                }
                else
                {
                    throw new ArgumentException("没有对'" + key + "'节点进行配置。");
                }
            }
        }
    }
    public class LoadSettingsElement : ConfigurationElement
    {
        [ConfigurationProperty("key", IsRequired = true)]
        public string Key
        {
            get { return (string)base["key"]; }
            set { base["key"] = value; }
        }
        [ConfigurationProperty("value", IsRequired = true)]
        public string Value
        {
            get { return Secret.DecryptDes((string)base["value"]); }
            set { base["value"] = value; }
        }
    }

    public sealed class CustomerSection : ConfigurationSection
    {
        [ConfigurationProperty("ClientList", IsRequired = true)]
        public LoadSettingsCollection LoadSettings
        {
            get { return (LoadSettingsCollection)base["ClientList"]; }
        }
        [ConfigurationProperty("SelectFields", IsRequired = true)]
        public LoadSettingsCollection SelectFields
        {
            get { return (LoadSettingsCollection)base["SelectFields"]; }
            set { base["SelectFields"] = value; }
        }
    }
}
