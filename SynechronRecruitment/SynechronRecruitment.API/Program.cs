using SynechronRecruitment.Agent;
using SynechronRecruitment.Agent.Plugins;
using SynechronRecruitment.Agent.Services;
using SynechronRecruitment.Core.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Synechron Recruitment Agent API", Version = "v1" });
});

// ── Core services (existing business logic) ──────────────────────────────────
builder.Services.AddScoped<IBenchQueryService, BenchQueryService>();
builder.Services.AddScoped<IResumeFormatterService, ResumeFormatterService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

// ── Agent layer ───────────────────────────────────────────────────────────────
builder.Services.AddScoped<AnonymiserService>();
builder.Services.AddScoped<BenchQueryPlugin>();
builder.Services.AddScoped<ResumeFormatterPlugin>();
builder.Services.AddScoped<NotificationPlugin>();
builder.Services.AddScoped<RecruitmentAgentService>();

// Kernel is Singleton — stateless, safe to share across requests
builder.Services.AddSingleton(sp =>
    AgentKernelBuilder.Build(
        sp.GetRequiredService<IConfiguration>(),
        sp
    )
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
