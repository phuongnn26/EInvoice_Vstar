using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SINVOICE.Helpers
{
    public static class AppSettings
    {
        //public static string ServerIP
        //{
        //    get { return Encryptor.DecryptString(ConfigurationManager.AppSettings["SAPServerIP"], Utils.PASS_PHRASE); }
        //    set { AddOrUpdateAppSettings("SAPServerIP", Encryptor.EncryptString(value, Utils.PASS_PHRASE)); }
        //}
        public static string ServerTypes
        {
            //get { return ConfigurationManager.AppSettings["ServerTypes"]; }
            get { return Encryptor.DecryptString(ConfigurationManager.AppSettings["ServerTypes"], Utils.PASS_PHRASE); }
            set { AddOrUpdateAppSettings("ServerTypes", Encryptor.EncryptString(value, Utils.PASS_PHRASE)); }
        }
        public static string DbUserName
        {
            get { return Encryptor.DecryptString(ConfigurationManager.AppSettings["DbUserName"], Utils.PASS_PHRASE); }
            set { AddOrUpdateAppSettings("DbUserName", Encryptor.EncryptString(value, Utils.PASS_PHRASE)); }
        }
        public static string DbPassword
        {
            get { return Encryptor.DecryptString(ConfigurationManager.AppSettings["DbPassword"], Utils.PASS_PHRASE); }
            set { AddOrUpdateAppSettings("DbPassword", Encryptor.EncryptString(value, Utils.PASS_PHRASE)); }
        }
        //public static string LicenseServer
        //{
        //    get { return Encryptor.DecryptString(ConfigurationManager.AppSettings["LicenseServer"], Utils.PASS_PHRASE); }
        //    set { AddOrUpdateAppSettings("LicenseServer", Encryptor.EncryptString(value, Utils.PASS_PHRASE)); }
        //}
        public static string ServerNode
        {
            get { return Encryptor.DecryptString(ConfigurationManager.AppSettings["ServerNode"], Utils.PASS_PHRASE); }
            set { AddOrUpdateAppSettings("ServerNode", Encryptor.EncryptString(value, Utils.PASS_PHRASE)); }
        }
        public static string DbCompany
        {
            get { return Encryptor.DecryptString(ConfigurationManager.AppSettings["DbCompany"], Utils.PASS_PHRASE); }
            set { AddOrUpdateAppSettings("DbCompany", Encryptor.EncryptString(value, Utils.PASS_PHRASE)); }
        }

        //public static string BaseUrl
        //{
        //    get { return Encryptor.DecryptString(ConfigurationManager.AppSettings["BaseUrl"], Utils.PASS_PHRASE); }
        //    set { AddOrUpdateAppSettings("BaseUrl", Encryptor.EncryptString(value, Utils.PASS_PHRASE)); }
        //}

        public static void AddOrUpdateAppSettings(string key, string value)
        {
            try
            {
                var configFile = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                var settings = configFile.AppSettings.Settings;
                if (settings[key] == null)
                {
                    settings.Add(key, value);
                }
                else
                {
                    settings[key].Value = value;
                }
                configFile.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection(configFile.AppSettings.SectionInformation.Name);
            }
            catch (ConfigurationErrorsException)
            {
                Console.WriteLine("Error writing app settings");
            }
        }
    }
}
