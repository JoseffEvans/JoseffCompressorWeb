namespace Models.Requests {
    public class TrimRequestRequest {
        public required string FilePath { get; set; }
        public required string OutName { get; set; }
        public required int FromSeconds { get; set; }
        public required int ToSeconds { get; set; }
        public required double BitRateMB { get; set; }
        public required int WidthPx { get; set; }
        public required int SlowMotion { get; set; }

        public TrimRequest ToTrimRequest() => new TrimRequest {
            FilePath = FilePath,
            OutName = OutName,
            From = TimeSpan.FromSeconds(FromSeconds),
            To = TimeSpan.FromSeconds(ToSeconds),
            BitRateMB = BitRateMB,
            WidthPx = WidthPx,
            SlowMotion = SlowMotion
        };
    }
}
