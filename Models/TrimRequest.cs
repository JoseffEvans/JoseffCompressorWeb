namespace Models
{
    public class TrimRequest
    {
        public required string FilePath { get; set; }
        public required string OutName { get; set; }
        public required TimeSpan From { get; set; }
        public required TimeSpan To { get; set; }
        public required double BitRateMB { get; set; }
        public required int WidthPx { get; set; }
        public int SlowMotion { get; set; } = 0;
    }
}
