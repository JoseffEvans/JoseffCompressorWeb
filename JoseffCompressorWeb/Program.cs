using FfmpegWrapper;
using JoseffCompressorWeb;
using JoseffCompressorWeb.Endpoints;
using Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddSingleton<AppSettings>(_ => AppSettings.Get())
    .AddSingleton<IFfmpegExecutor, FfmpegExecutor>()
    .AddSingleton<IFfmpegQueue, FfmpegQueueue>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapFileEndpoints();
app.MapFfmpegEndpoints();

app.Run();
