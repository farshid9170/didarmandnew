using System.IO.Compression;
using System.Reflection;
using Didar.Common.WebFramework;
using Didar.Common.WebFramework.Mapper.Mapster;
using Didar.Common.WebFramework.Mediatr;
using Didar.Common.WebFramework.MiniProfiler;
using Didar.Common.WebFramework.Scrutor;
using Didar.Common.WebFramework.Serilog;
using Didar.Common.WebFramework.SqlServer;
using Didar.Common.WebFramework.Swagger;
using Melad.CleanArchitecture.Application.Features.Videos.Commands;
using Melad.CleanArchitecture.Application.Features.Videos.DTO;
using Melad.CleanArchitecture.Application.Features.Videos.Repositories;
using Melad.CleanArchitecture.Infrastructure.Models;
using Melad.CleanArchitecture.WebApi.Middlewares;
using Microsoft.AspNetCore.ResponseCompression;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;

var builder = WebApplication.CreateBuilder(args);
builder.Host.AddSerilog();
var services = builder.Services;
services.AddScrutor(typeof(Didarlocal1Context).Assembly, typeof(IVideoRepository).Assembly
);

// services.AddSqlServerDatabase<Didarlocal1Context>(builder.Configuration);
services.AddMiniProfiler();
services.AddMapster(Assembly.GetExecutingAssembly());
services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("Dev"))
    .WithMetrics(metrics =>
        metrics
            .AddAspNetCoreInstrumentation()
            .AddRuntimeInstrumentation()
            .AddPrometheusExporter()
    );
services.AddMinimalMvc();
services.AddResponseCompression(opts =>
    {
        opts.EnableForHttps = true;
        opts.Providers.Add<BrotliCompressionProvider>();
        opts.Providers.Add<GzipCompressionProvider>();
    })
    .Configure<BrotliCompressionProviderOptions>(opt => opt.Level = CompressionLevel.Fastest)
    .Configure<GzipCompressionProviderOptions>(opt => opt.Level = CompressionLevel.Fastest);
services.AddEndpointsApiExplorer();
services.AddCustomApiVersioning()
    .AddMediatR(typeof(AddVideoCommand).Assembly)
    .AddSwagger("/api/v1/user/Token")
    .AddControllers();
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerAndUI();
}
else
{
    app.UseResponseCompression();

}
app.UseMiniProfiler();
app.UseHttpsRedirection();
app.UseCustomExceptionHandler();
app.MapControllers();
app.Run();