using ParkingGarage.Api.ErrorHandling;
using ParkingGarage.Api.Extensions;
using ParkingGarage.Application;
using ParkingGarage.Infrastructure;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Configuration.AddJsonFile("errorCatalog.json", optional: true, reloadOnChange: false);

    builder.Host.UseSerilog((context, services, loggerConfiguration) => loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services));

    builder.Services.AddControllers();
    builder.Services
        .AddGarageOptions(builder.Configuration)
        .AddApplication()
        .AddInfrastructure(provider => provider.GetRequiredService<IConfiguration>().GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is not configured."))
        .AddErrorHandling(builder.Configuration)
        .AddApiDocumentation();

    var app = builder.Build();

    app.UseSerilogRequestLogging();
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    if (app.Configuration.GetValue<bool>("Swagger:Enabled"))
    {
        app.UseApiDocumentation();
    }

    app.MapControllers();

    if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
    {
        await app.Services.MigrateDatabaseAsync();
    }

    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "The application stopped unexpectedly");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}

public partial class Program;
