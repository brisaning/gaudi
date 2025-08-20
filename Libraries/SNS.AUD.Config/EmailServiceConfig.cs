using System;
using System.Configuration;
using System.Reflection;

namespace SNS.AUD.Config
{
    [Serializable()]
    public class EmailServiceConfig : ConfigurationSection
    {
        public static EmailServiceConfig GetConfiguration(String configPath)
        {            
            ExeConfigurationFileMap map = new ExeConfigurationFileMap();
            map.ExeConfigFilename = configPath;
            Configuration ConfigFile = ConfigurationManager.OpenMappedExeConfiguration(map, ConfigurationUserLevel.None);
            EmailServiceConfig Config = (EmailServiceConfig)ConfigFile.Sections["EmailServiceConfig"];
            return Config;
        }

        [ConfigurationProperty("SmtpClient", DefaultValue = "smtp.office365.com", IsRequired = true)]
        public String SmtpClient
        {
            get
            {
                return (String)this["SmtpClient"];
            }
            set
            {
                this["SmtpClient"] = value;
            }
        }
        [ConfigurationProperty("Port", DefaultValue = "587", IsRequired = true)]
        public int Port
        {
            get
            {
                return (int)this["Port"];
            }
            set
            {
                this["Port"] = value;
            }
        }
        [ConfigurationProperty("CredentialUserName", DefaultValue = "", IsRequired = true)]
        public String CredentialUserName
        {
            get
            {
                return (String)this["CredentialUserName"];
            }
            set
            {
                this["CredentialUserName"] = value;
            }
        }
        [ConfigurationProperty("CredentialPassword", DefaultValue = "", IsRequired = true)]
        public String CredentialPassword
        {
            get
            {
                return (String)this["CredentialPassword"];
            }
            set
            {
                this["CredentialPassword"] = value;
            }
        }
        [ConfigurationProperty("ReplyAddress", DefaultValue = "", IsRequired = true)]
        public String ReplyAddress
        {
            get
            {
                return (String)this["ReplyAddress"];
            }
            set
            {
                this["ReplyAddress"] = value;
            }
        }
        [ConfigurationProperty("EnableSsl", DefaultValue = "true", IsRequired = true)]
        public Boolean EnableSsl
        {
            get
            {
                return (Boolean)this["EnableSsl"];
            }
            set
            {
                this["EnableSsl"] = value;
            }
        }
        [ConfigurationProperty("UseDefaultCredentials", DefaultValue = "true", IsRequired = true)]
        public Boolean UseDefaultCredentials
        {
            get
            {
                return (Boolean)this["UseDefaultCredentials"];
            }
            set
            {
                this["UseDefaultCredentials"] = value;
            }
        }
    }
}
