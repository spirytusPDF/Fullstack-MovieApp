using Microsoft.EntityFrameworkCore;
using MoviesWeb.Server.ServiceExtensions;
using Repositories.Contexts;
using Serilog;
using Stripe;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(op => op.UseSqlServer(builder.Configuration.GetConnectionString("def")));
//.AddInterceptors(new QueryTimingInterceptor())) in case we need to track the amount of time EACH DB query took


builder.Services.AddIdentityAndJWT(builder.Configuration);

builder.Services.AddApplicationServices();
builder.Services.AddExternalClients(builder.Configuration);

builder.Services.AddAllValidators();

builder.Services.SetUpMapper();

builder.Services.ConnectSwaggerWithAuth();

builder.Services.AddSingleton<Microsoft.Extensions.Logging.ILogger>(sp =>
    sp.GetRequiredService<ILoggerFactory>().CreateLogger("Repositories.SessionsRepo"));

builder.Services.AddSerilog((context, configuration) =>
{
    configuration.ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(context)
        .Enrich.FromLogContext();
}, preserveStaticLogger: false);

StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];

var app = builder.Build();

app.UseDefaultFiles();
app.MapStaticAssets();


app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI();




app.UseHttpsRedirection();
app.UseSerilogRequestLogging(option =>
{
    option.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        var userId = httpContext.User?.FindFirst("sub")?.Value
        ?? httpContext.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
          ?? "anonymous";
        diagnosticContext.Set("UserId", userId);
        diagnosticContext.Set("TraceId", httpContext.TraceIdentifier);
    };
});

app.UseAuthentication();
app.UseAuthorization();
app.UseCors("AllowAngularApp");
app.MapControllers();

app.MapFallbackToFile("/index.html");


app.Run();
