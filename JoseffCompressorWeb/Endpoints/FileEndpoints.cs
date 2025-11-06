using Models.Responses;

namespace JoseffCompressorWeb {
    public static class FileEndpoints {

        public static void MapFileEndpoints(this WebApplication app) {
            app.MapGet("/api/video", (string path) => {
                if (!File.Exists(path))
                    return Results.NotFound();

                var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);

                return Results.File(stream, contentType: "video/mp4", enableRangeProcessing: true);
            });

            app.MapGet("api/getNext", (string currentFile) => {
                if (!File.Exists(currentFile))
                    return Results.NotFound();

                var currentFileInfo = new FileInfo(currentFile);

                var next = Directory.GetFiles(Path.GetDirectoryName(currentFile)!)?
                    .Select(fileName => new FileInfo(fileName))
                    .Where(fileInfo => fileInfo.CreationTime > currentFileInfo.CreationTime)
                    .OrderBy(fileInfo => fileInfo.CreationTime)
                    .FirstOrDefault();

                if (next is not null)
                    return Results.Ok(new GetUriResponse {
                        NewUri = true,
                        Uri = next.FullName
                    });
                else
                    return Results.Ok(new GetUriResponse{
                        NewUri = false,
                        Uri = currentFile
                    });
            });

            app.MapGet("api/getPrev", (string currentFile) => {
                if (!File.Exists(currentFile))
                    return Results.NotFound();

                var currentFileInfo = new FileInfo(currentFile);

                var prev = Directory.GetFiles(Path.GetDirectoryName(currentFile)!)?
                    .Select(fileName => new FileInfo(fileName))
                    .Where(fileInfo => fileInfo.CreationTime < currentFileInfo.CreationTime)
                    .OrderByDescending(fileInfo => fileInfo.CreationTime)
                    .FirstOrDefault();

                if (prev is not null)
                    return Results.Ok(new GetUriResponse {
                        NewUri = true,
                        Uri = prev.FullName
                    });
                else
                    return Results.Ok(new GetUriResponse {
                        NewUri = false,
                        Uri = currentFile
                    });
            });
        }
    }
}