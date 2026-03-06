using Microsoft.EntityFrameworkCore;
using MoodleOps.Application.Interfaces;
using MoodleOps.Application.Services;
using MoodleOps.Infrastructure.Data;
using MoodleOps.Infrastructure.Gateways;
using MoodleOps.Infrastructure.Logging;
using MoodleOps.Infrastructure.Options;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/moodleops-api-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<MoodleApiOptions>(
    builder.Configuration.GetSection(MoodleApiOptions.SectionName));

builder.Services.AddDbContext<MoodleOpsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient<IMoodleGateway, MoodleGateway>();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IEnrolmentService, EnrolmentService>();
builder.Services.AddScoped<IAuditService, AuditService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program;