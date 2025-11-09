using FfmpegWrapper;
using JoseffCompressorWeb;
using JoseffCompressorWeb.Endpoints;
using Settings;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddSingleton<AppSettings>(_ => AppSettings.Get())
    .AddSingleton<IFfmpegExecutor, FfmpegExecutor>()
    .AddSingleton<IFfmpegQueue, FfmpegQueueue>();

var app = builder.Build();

var ffmpeg = app.Services.GetRequiredService<IFfmpegExecutor>();
ffmpeg.ExecCompleteHandlers.Add(new Action<FfmpegCompleteEvent>(e => {
    Console.WriteLine($"Complete: {JsonSerializer.Serialize(new {
        e.Id,
        e.ThrewException,
        e.Exception?.Message,
        InnerMessage = e.Exception?.InnerException?.Message,
        e.Exception?.StackTrace,
        InnerStack = e.Exception?.InnerException?.StackTrace
    }, new JsonSerializerOptions {
        WriteIndented = true
    })}");
}));
ffmpeg.ConsoleOutputHandlers.Add(new Action<FfmpegConsoleOutput>(e => {
    Console.WriteLine($"Console: {e.Text}");
}));

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapFileEndpoints();
app.MapFfmpegEndpoints();

app.Run();
