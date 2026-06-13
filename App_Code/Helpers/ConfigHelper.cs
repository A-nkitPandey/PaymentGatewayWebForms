using System;
using System.Configuration;

namespace PaymentGatewayDemo.Helpers
{
    public static class ConfigHelper
    {
        public static string GetConnectionString(string name)
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[name];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new InvalidOperationException("Connection string not configured: " + name);
            }

            return settings.ConnectionString;
        }

        public static bool GetBooleanAppSetting(string key, bool defaultValue)
        {
            string value = ConfigurationManager.AppSettings[key];
            bool parsed;

            return bool.TryParse(value, out parsed) ? parsed : defaultValue;
        }

        public static string GetAppSetting(string key, string defaultValue)
        {
            string value = ConfigurationManager.AppSettings[key];
            return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
        }
    }
}
