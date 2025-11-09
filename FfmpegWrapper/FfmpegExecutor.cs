using Models;
using Settings;
using System.Diagnostics;
using System.Text.Json;
using System;
using System.IO;

namespace FfmpegWrapper {
    public class FfmpegExecutor : IFfmpegExecutor {

        public List<Action<FfmpegConsoleOutput>> ConsoleOutputHandlers { get; set; } = new List<Action<FfmpegConsoleOutput>>();
        public List<Action<FfmpegCompleteEvent>> ExecCompleteHandlers { get; set; } = new List<Action<FfmpegCompleteEvent>>();
        private readonly object _outputLock = new();
        private readonly object _completeLock = new();

        AppSettings Settings { get; set; }

        public FfmpegExecutor(AppSettings settings) {
            Settings = settings;
        }

        public void Execute(int id, TrimRequest request) {
            Task.Run(() => {
                try {
                    var args = GetTrimArguments(request);

                    var exePath = Path.IsPathRooted(Settings.FfmpegPath)
                        ? Path.GetFullPath(Path.Combine(Settings.FfmpegPath, Settings.FfmpegExe))
                        : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, Settings.FfmpegPath, Settings.FfmpegExe));

                    Console.WriteLine($"Executing ffmpeg: {JsonSerializer.Serialize(new {
                        ExePath = exePath,
                        Args = args
                    }, new JsonSerializerOptions{ WriteIndented = true } )}");

                    using var process = new Process {
                        StartInfo = new ProcessStartInfo {
                            FileName = exePath,
                            Arguments = args,
                            UseShellExecute = false,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            CreateNoWindow = true
                        }
                    };

                    void OnConsoleOutput(object sender, DataReceivedEventArgs e) {
                        if (e.Data is not null) {
                            var output = new FfmpegConsoleOutput {
                                Id = id,
                                IsError = false,
                                Text = e.Data
                            };

                            lock (_outputLock) 
                                foreach (var handler in ConsoleOutputHandlers)
                                    handler(output);
                        }
                    }

                    void OnConsoleError(object sender, DataReceivedEventArgs e) {
                        if (e.Data is not null) {
                            var output = new FfmpegConsoleOutput {
                                Id = id,
                                IsError = true,
                                Text = e.Data
                            };

                            lock(_outputLock)
                                foreach (var handler in ConsoleOutputHandlers) 
                                    handler(output);
                        }
                    }

                    process.OutputDataReceived += OnConsoleOutput;
                    process.ErrorDataReceived += OnConsoleError;

                    process.Start();
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();
                    process.WaitForExit();

                    process.OutputDataReceived -= OnConsoleOutput;
                    process.ErrorDataReceived -= OnConsoleError;

                    var completeEvent = new FfmpegCompleteEvent {
                        Id = id,
                        StatusCode = process.ExitCode,
                        ThrewException = false || process.ExitCode < 0
                    };

                    lock(_completeLock)
                        foreach (var handler in ExecCompleteHandlers)
                            handler(completeEvent);

                } catch (Exception ex) {
                    var completeEvent = new FfmpegCompleteEvent {
                        Id = id,
                        StatusCode = -1,
                        ThrewException = true,
                        Exception = ex
                    };
                    lock (_completeLock)
                        foreach (var handler in ExecCompleteHandlers)
                            handler(completeEvent);
                }
            });
        }

        public string GetTrimArguments(TrimRequest request) {
            // Build a single-line argument string (no newlines / indentation).
            var parts = new List<string> {
                "-y",
                "-i", $"\"{request.FilePath}\"",
                "-ss", request.From.ToString(@"hh\:mm\:ss"),
                "-to", request.To.ToString(@"hh\:mm\:ss"),
                "-vf", $"scale={request.WidthPx}:-1",
                "-c:v", "hevc_amf",
                "-b:v", $"{request.BitRateMB}M",
                "-quality", "quality",
                "-c:a", "aac",
                "-b:a", "192k",
                $"\"{GetFileName(request)}\""
            };

            return string.Join(' ', parts);
        }

        string GetFileName(TrimRequest req) {
            var dir = Path.GetDirectoryName(req.FilePath);

            var filename = string.IsNullOrWhiteSpace(req.OutName)
                ? $"{Path.GetFileNameWithoutExtension(req.FilePath)}-output.{Path.GetExtension(req.FilePath)}"
                : req.OutName.Contains('.')
                ? req.OutName
                : $"{req.OutName}.mp4";

            return Path.Join(dir, filename);
        }
    }
}
