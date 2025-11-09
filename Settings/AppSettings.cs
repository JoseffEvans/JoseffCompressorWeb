using Microsoft.Extensions.Configuration;
using Models;
using System.Text.Json;

namespace Settings {
    public class AppSettings {

        public required string FfmpegPath { get; set; }
        public required string FfmpegExe { get; set; }
        public required int NFfmpegInstances { get; set; }
        public required int MiddleMouseAddTimeSeconds { get; set; }
        public required double SkipSeconds { get; set; }
        public required IList<SavedDir> SavedDirs { get; set; }

        static AppSettings? Instance { get; set; }

        public static AppSettings Get() {
            Instance ??= new ConfigurationBuilder()
                .AddJsonFile("MySettings.json")
                .Build()
                .Get<AppSettings>() ?? throw new Exception("Failed to genereate settings from AppSettings.json");

            return Instance;
        }

        public static void Save() {
            var instance = Get();
            lock (instance) { 
                File.WriteAllText(
                    "MySettings.json",
                    JsonSerializer.Serialize(instance, new JsonSerializerOptions {
                        WriteIndented = true
                    })
                );
            }
        }
    }
}
