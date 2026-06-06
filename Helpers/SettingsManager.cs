using EyePatcher.Models;
using System;
using System.IO;
using System.Reflection;
using System.Xml.Serialization;

namespace EyePatcher.Helpers
{
    public static class SettingsManager
    {
        public static string SettingsPath 
        { 
            get 
            {
                return Path.Combine(ConfigDirectory, "settings.xml");
            } 
        }

        public static string ConfigDirectory 
        { 
            get 
            {
                return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            } 
        }

        public static Settings LoadSettings()
        {
            Settings settings = null;
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var serializer = new XmlSerializer(typeof(Settings));
                    using (var reader = new StreamReader(SettingsPath))
                    {
                        settings = (Settings)serializer.Deserialize(reader);
                    }
                }
            }
            catch
            {
            }
            return settings ?? new Settings();
        }

        public static void SaveSettings(Settings settings)
        {
            try
            {
                var directory = Path.GetDirectoryName(SettingsPath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                var serializer = new XmlSerializer(typeof(Settings));
                using (var writer = new StreamWriter(SettingsPath))
                {
                    serializer.Serialize(writer, settings);
                }
            }
            catch
            {
            }
        }
    }
}