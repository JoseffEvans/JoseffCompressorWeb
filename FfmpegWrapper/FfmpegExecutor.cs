using Models;
using Settings;
using System.Diagnostics;

namespace FfmpegWrapper {
    public class FfmpegExecutor : IFfmpegExecutor {

        public List<Action<FfmpegConsoleOutput>> ConsoleOutputHandlers { get; set; } = [];
        public List<Action<FfmpegCompleteEvent>> ExecCompleteHandlers { get; set; } = [];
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
                    using var process = new Process {
                        StartInfo = new ProcessStartInfo(
                            Settings.FfmpegPath,
                            args
                        ) {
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
                        ThrewException = false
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
            return $"""
                    -i "{request.FilePath}"
                    -ss {request.From:hh\:mm\:ss}
                    -to {request.To:hh\:mm\:ss}
                    -vf scale={request.WidthPx}:-1
                    -c:v hevc_amf 
                    -b:v "{request.BitRateMB}M" 
                    -quality quality 
                    -c:a aac 
                    -b:a 192k 
                    "{request.OutName}"
                """;
        }
    }
}
