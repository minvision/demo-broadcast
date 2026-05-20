using System;
using System.Configuration;

namespace DemoBroadcast
{
    public class MulticastConfig
    {
        public string MulticastGroup { get; private set; }
        public int Port { get; private set; }
        public string BindIp { get; private set; }

        public static MulticastConfig Load()
        {
            var config = new MulticastConfig();

            config.MulticastGroup = ReadString("MulticastGroup", "239.0.0.222");
            config.Port = ReadInt("Port", 5000);
            config.BindIp = ReadString("BindIp", string.Empty);

            return config;
        }

        private static string ReadString(string key, string defaultValue)
        {
            var value = ConfigurationManager.AppSettings[key];
            return string.IsNullOrWhiteSpace(value) ? defaultValue : value.Trim();
        }

        private static int ReadInt(string key, int defaultValue)
        {
            int value;
            return int.TryParse(ConfigurationManager.AppSettings[key], out value) ? value : defaultValue;
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(MulticastGroup))
            {
                throw new InvalidOperationException("未配置多播组地址(MulticastGroup)。");
            }

            if (Port <= 0 || Port > 65535)
            {
                throw new InvalidOperationException("配置的端口号(Port)无效。");
            }
        }
    }
}