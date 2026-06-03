using System.Text.Json;

namespace UIAutomation.SauceDemo.Config
{
    public static class ConfigReader
    {
        private static readonly JsonElement _config;
        
        static ConfigReader()
        {
            var configPath = Path.Combine(AppContext.BaseDirectory, "Config", "testsettings.json");
            var json = File.ReadAllText(configPath);
            _config = JsonDocument.Parse(json).RootElement;
        }

        public static string BaseURL => _config.GetProperty(nameof(BaseURL)).GetString()!;
        public static string Browser => _config.GetProperty(nameof(Browser)).GetString()!;
        public static bool Headless => _config.GetProperty(nameof(Headless)).GetBoolean();
    }
}