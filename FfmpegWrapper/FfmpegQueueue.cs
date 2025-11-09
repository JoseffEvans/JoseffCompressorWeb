using Models;
using Settings;

namespace FfmpegWrapper
{
    public class FfmpegQueueue: IFfmpegQueue
    {
        AppSettings Settings { get; init; }
        IFfmpegExecutor Ffmpeg { get; init; }

        int CurrentId { get; set; }

        public List<QueueItem> Queue { get; init; }

        public FfmpegQueueue(IFfmpegExecutor ffmpeg, AppSettings settings) {
            Ffmpeg = ffmpeg;
            Ffmpeg.ExecCompleteHandlers.Add(Complete);
            Settings = settings;
            Queue = [];
        }

        public int Add(TrimRequest request) {
            CurrentId++;
            Queue.Add(new QueueItem {
                Id = CurrentId,
                TrimRequest = request,
                Status = QueueStatus.NotStarted
            });
            StartNext();
            return CurrentId;
        }

        void StartNext() {
            var next = Next;
            if (next is null) return;

            if(NActive <= Settings.NFfmpegInstances) {
                next.Status = QueueStatus.Started;
                Ffmpeg.Execute(next.Id, next.TrimRequest);
            }
        }

        int NActive =>
            Queue.Where(item => item.Status == QueueStatus.Started).Count();

        QueueItem? Next =>
            Queue.Where(item => item.Status == QueueStatus.NotStarted)
                .OrderBy(item => item.Id)
                .FirstOrDefault();

        void Complete(FfmpegCompleteEvent e) {
            var item = Queue.Where(item => item.Id == e.Id)
                .First();
            item.Status = !e.ThrewException ? QueueStatus.Complete : QueueStatus.Error;
            if (e.ThrewException) item.Error = e.Exception?.Message ?? "";
            StartNext();
        }

        public enum QueueStatus {
            NotStarted,
            Started,
            Complete,
            Error
        }

        public class QueueItem {
            public required int Id { get; set; }
            public required TrimRequest TrimRequest { get; set; }
            public required QueueStatus Status {get; set;}
            public string Error { get; set; } = "";
        }
    }
}
