using System;
using System.Configuration;

namespace SNS.AuthServer.Config
{
    [Serializable()]
    public class AuthServerConfig : ConfigurationSection
    {
        public static AuthServerConfig GetConfiguration(String configPath)
        {
            ExeConfigurationFileMap map = new ExeConfigurationFileMap();
            map.ExeConfigFilename = configPath;
            Configuration ConfigFile = ConfigurationManager.OpenMappedExeConfiguration(map, ConfigurationUserLevel.None);
            AuthServerConfig Config = (AuthServerConfig)ConfigFile.Sections["AuthServerConfig"];
            return Config;
        }

        [ConfigurationProperty("Paths")]
        public Paths Paths
        {
            get
            {
                return (Paths)this["Paths"];
            }
            set
            {
                this["Paths"] = value;
            }
        }

        [ConfigurationProperty("ClientCollection")]
        public ClientCollection ClientCollection
        {
            get { return ((ClientCollection)(base["ClientCollection"])); }
            set { base["ClientCollection"] = value; }
        }
    }

    public class Paths : ConfigurationElement
    {

        [ConfigurationProperty("AuthorizationServerBaseAddress", DefaultValue = "", IsRequired = true)]
        public String AuthorizationServerBaseAddress
        {
            get { return (String)this["AuthorizationServerBaseAddress"]; }
            set { this["AuthorizationServerBaseAddress"] = value; }
        }

        [ConfigurationProperty("ResourceServerBaseAddress", DefaultValue = "", IsRequired = true)]
        public String ResourceServerBaseAddress
        {
            get { return (String)this["ResourceServerBaseAddress"]; }
            set { this["ResourceServerBaseAddress"] = value; }
        }

        [ConfigurationProperty("ImplicitGrantCallBackPath", DefaultValue = "", IsRequired = true)]
        public String ImplicitGrantCallBackPath
        {
            get { return (String)this["ImplicitGrantCallBackPath"]; }
            set { this["ImplicitGrantCallBackPath"] = value; }
        }

        [ConfigurationProperty("AuthorizeCodeCallBackPath", DefaultValue = "", IsRequired = true)]
        public String AuthorizeCodeCallBackPath
        {
            get { return (String)this["AuthorizeCodeCallBackPath"]; }
            set { this["AuthorizeCodeCallBackPath"] = value; }
        }

        [ConfigurationProperty("AuthorizePath", DefaultValue = "", IsRequired = true)]
        public String AuthorizePath
        {
            get { return (String)this["AuthorizePath"]; }
            set { this["AuthorizePath"] = value; }
        }

        [ConfigurationProperty("TokenPath", DefaultValue = "", IsRequired = true)]
        public String TokenPath
        {
            get { return (String)this["TokenPath"]; }
            set { this["TokenPath"] = value; }
        }

        [ConfigurationProperty("LoginPath", DefaultValue = "", IsRequired = true)]
        public String LoginPath
        {
            get { return (String)this["LoginPath"]; }
            set { this["LoginPath"] = value; }
        }

        [ConfigurationProperty("LogoutPath", DefaultValue = "", IsRequired = true)]
        public String LogoutPath
        {
            get { return (String)this["LogoutPath"]; }
            set { this["LogoutPath"] = value; }
        }

        [ConfigurationProperty("MePath", DefaultValue = "", IsRequired = true)]
        public String MePath
        {
            get { return (String)this["MePath"]; }
            set { this["MePath"] = value; }
        }

        public string GetPropertyValue(string property)
        {
            return GetType().GetProperty(property).GetValue(this, null).ToString();
        }
    }

    [ConfigurationCollection(typeof(Client))]
    public class ClientCollection : ConfigurationElementCollection
    {
        protected override ConfigurationElement CreateNewElement()
        {
            return new Client();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((Client)(element)).Id;
        }

        public Client this[int idx]
        {
            get { return (Client)BaseGet(idx); }
            set { throw new NotImplementedException("No implementado"); }
        }

        public new Client this[string key]
        {
            get { return (Client)BaseGet(key); }
            set { throw new NotImplementedException("No implementado"); }
        }

        public void add(ConfigurationElement element)
        {
            base.BaseAdd(element);
        }
    }

    public class Client : ConfigurationElement
    {
        [ConfigurationProperty("Id", DefaultValue = "", IsKey = true, IsRequired = false)]
        public string Id
        {
            get { return ((string)(base["Id"])); }
            set { base["Id"] = value; }
        }

        [ConfigurationProperty("Key", DefaultValue = "", IsKey = false, IsRequired = false)]
        public string Key
        {
            get { return ((string)(base["Key"])); }
            set { base["Key"] = value; }
        }

        [ConfigurationProperty("RedirectUrl", DefaultValue = "", IsKey = false, IsRequired = false)]
        public string RedirectUrl
        {
            get { return ((string)(base["RedirectUrl"])); }
            set { base["RedirectUrl"] = value; }
        }

    }

}