using Models;

namespace FfmpegWrapper {
    public interface IFfmpegExecutor {
        List<Action<FfmpegConsoleOutput>> ConsoleOutputHandlers { get; set; }
        List<Action<FfmpegCompleteEvent>> ExecCompleteHandlers { get; set; }
        void Execute(int id, TrimRequest request);
    }
}
