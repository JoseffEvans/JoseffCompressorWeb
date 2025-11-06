using Models;

namespace FfmpegWrapper {
    public interface IFfmpegQueue {
        List<FfmpegQueueue.QueueItem> Queue { get; }
        int Add(TrimRequest request);
    }
}
