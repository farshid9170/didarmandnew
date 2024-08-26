using Application.Features.Videos.Commands;
using Didar.Common.WebFramework;
using Didar.Common.WebFramework.Mapper.Mapster;
using Didar.Common.WebFramework.Mediatr;
using Didar.Common.WebFramework.Serilog;
using Didar.Common.WebFramework.Swagger;
using Domain.DidarDan.Services;
using Infrastructure;
using Infrastructure.Services;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using Serilog;
using System.IO.Compression;
using System.Reflection;
using WebApi.Middlewares;
using WebApi.Tools;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Host.AddSerilog();
        var services = builder.Services;
        services.AddMiniProfiler();
        services.AddDbContext<DidarDanDbContext>(opt =>
        {
            opt.UseSqlServer(builder.Configuration.GetConnectionString("Didar"));
        });
        services.AddScoped<IDidarDanRepository, DidarDanRepository>();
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

        await using (var scope = app.Services.CreateAsyncScope())
        {
            var writeContext = scope.ServiceProvider.GetService<DidarDanDbContext>();
            await writeContext.Database.MigrateAsync();
            var seedData = new DataSeeder(writeContext);
            await seedData.SeedAsync();
        }
        app.UseSwaggerAndUI();
        app.UseResponseCompression();
        app.UseMiniProfiler();
        app.UseSerilogRequestLogging();
        app.UseHttpsRedirection();
        app.UseCustomExceptionHandler();
        app.MapControllers();
        app.UseStaticFiles();
        app.Run();
    }
}