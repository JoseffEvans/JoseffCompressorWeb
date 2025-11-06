using Microsoft.Extensions.Configuration;

namespace Settings {
    public class AppSettings {

        public required string FfmpegPath { get; set; }
        public required string FfmpegExe { get; set; }
        public required int NFfmpegInstances { get; set; }
        public required int MiddleMouseAddTimeSeconds { get; set; }
        public required double SkipSeconds { get; set; }


        static AppSettings? Instance { get; set; }

        public static AppSettings Get() {
            Instance ??= new ConfigurationBuilder()
                .AddJsonFile("MySettings.json")
                .Build()
                .Get<AppSettings>() ?? throw new Exception("Failed to genereate settings from AppSettings.json");

            return Instance;
        }
    }
}
