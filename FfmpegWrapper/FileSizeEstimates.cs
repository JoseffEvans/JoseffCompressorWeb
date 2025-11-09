namespace FfmpegWrapper {
    public class FileSizeEstimates {

        public static double EstimateFileSize(
            int durationSeconds,
            int width,
            int bitrate
        ) => (((bitrate * durationSeconds) / 8) * Efficiency(width)) * 1.1;

        static double Efficiency(int res) =>
            res switch {
                <= 854 => 0.85,
                <= 1280 => 0.85,
                <= 1920 => 0.90,
                <= 2560 => 0.95,
                _ => 1.0          
            };
    }
}
