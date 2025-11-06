using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FfmpegWrapper
{
    public class FfmpegCompleteEvent
    {
        public required int Id { get; set; }
        public required int StatusCode { get; set; }
        public required bool ThrewException { get; set; }
        public Exception? Exception { get; set; }
    }
}
