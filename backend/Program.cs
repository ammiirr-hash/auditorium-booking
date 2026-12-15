using backend.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IAppInfoService, AppInfoService>();
builder.Services.AddSingleton<TicketService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => Results.Ok("ok"));

app.MapGet("/info", (IAppInfoService appInfoService) =>
    Results.Ok(new
    {
        Application = appInfoService.GetApplicationName(),
        Environment = app.Environment.EnvironmentName,
        Version = "Lab 7"
    }));

app.UseAuthorization();
app.MapControllers();

app.Run();