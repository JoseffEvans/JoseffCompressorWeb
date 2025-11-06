using FfmpegWrapper;
using Microsoft.AspNetCore.Mvc;
using Models.Requests;

namespace JoseffCompressorWeb.Endpoints {
    public static class FfmpegEndpoints {

        public static void MapFfmpegEndpoints(this WebApplication app) {
            app.MapGet("/api/getQueue", (IFfmpegQueue queue) => {
                return Results.Ok(queue.Queue.Select(q => new {
                    q.Id,
                    Status = Enum.GetName(q.Status),
                    q.TrimRequest.OutName,
                    q.TrimRequest.FilePath,
                    q.TrimRequest.To,
                    q.TrimRequest.From
                }));
            });

            app.MapPost("/api/addQueue", ([FromBody] TrimRequestRequest req, IFfmpegQueue queue) => {
                return Results.Ok(new {
                    Id = queue.Add(req.ToTrimRequest())
                });
            });
        }
    }
}
