using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Backend.BuildingBlocks.Exceptions;
using Backend.BuildingBlocks.Outbox;
using Backend.BuildingBlocks.Security;
using Backend.Data;
using Backend.Modules.Administration.Application;
using Backend.Modules.AiAgent.Application;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Calendar.Application;
using Backend.Modules.Discipline.Application;
using Backend.Modules.Finance.Application;
using Backend.Modules.Focus.Application;
using Backend.Modules.Gamification.Application;
using Backend.Modules.Goals.Application;
using Backend.Modules.Habits.Application;
using Backend.Modules.Health.Application;
using Backend.Modules.Identity.Application;
using Backend.Modules.Journal.Application;
using Backend.Modules.Knowledge.Application;
using Backend.Modules.Learning.Application;
using Backend.Modules.Notifications.Application;
using Backend.Modules.Planning.Application;
using Backend.Modules.ProfessionalDevelopment.Application;
using Backend.Modules.Profiles.Application;
using Backend.Modules.Projects.Application;
using Backend.Modules.Reviews.Application;
using Backend.Modules.Tasks.Application;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

if (File.Exists(".env"))
{
    Env.NoClobber().Load();
}

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Configure ConnectionStrings__DefaultConnection before starting the backend.");
}

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddHttpContextAccessor();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IActivityService, ActivityService>();
builder.Services.AddScoped<IGoalService, GoalService>();
builder.Services.AddScoped<IPlanningService, PlanningService>();
builder.Services.AddScoped<ISchedulingService, SchedulingService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IHabitService, HabitService>();
builder.Services.AddScoped<IDisciplineService, DisciplineService>();
builder.Services.AddScoped<ICalendarService, CalendarService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddSingleton<IAiProvider, DeterministicMockAiProvider>();
builder.Services.AddScoped<IAiAgentService, AiAgentService>();
builder.Services.AddScoped<IGamificationService, GamificationService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<ITimeAnalyticsService, TimeAnalyticsService>();
builder.Services.AddScoped<ILearningService, LearningService>();
builder.Services.AddScoped<IFinanceService, FinanceService>();
builder.Services.AddScoped<IFocusService, FocusService>();
builder.Services.AddScoped<ITimeManagementService, TimeManagementService>();
builder.Services.AddScoped<IProDevService, ProDevService>();
builder.Services.AddScoped<IHealthService, HealthService>();
builder.Services.AddScoped<IKnowledgeService, KnowledgeService>();
builder.Services.AddScoped<IJournalService, JournalService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddHostedService<OutboxProcessorService>();

var jwtSecret = builder.Configuration["Jwt:Secret"] ?? "dev-only-selfgrid-super-secret-signing-key-32-bytes-minimum!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "SelfGrid";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "SelfGrid.Web";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var sidRaw = context.Principal?.FindFirst("sid")?.Value;
                var subRaw = context.Principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                             ?? context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (!Guid.TryParse(sidRaw, out var sessionId) || !Guid.TryParse(subRaw, out var userId))
                {
                    context.Fail("Invalid token claims.");
                    return;
                }

                var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                var now = DateTimeOffset.UtcNow;
                var valid = await db.UserSessions.AnyAsync(
                    s => s.Id == sessionId && s.UserId == userId && !s.IsRevoked && s.ExpiresAtUtc > now,
                    context.HttpContext.RequestAborted);

                if (!valid)
                {
                    context.Fail("Session has been revoked or expired.");
                }
            }
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalDev", policy =>
        policy.WithOrigins(
                "http://localhost:4200",
                "https://localhost:4200",
                "https://selfgrid.pages.dev")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (args is ["--check-db"])
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var result = await db.Database.SqlQueryRaw<int>("SELECT 1").ToListAsync();
    if (result is not [1])
    {
        throw new InvalidOperationException("Unexpected database check result.");
    }

    Console.WriteLine("PostgreSQL check passed.");
    return;
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("LocalDev");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", utc = DateTimeOffset.UtcNow })).AllowAnonymous();
app.MapGet("/ready", async (AppDbContext db, CancellationToken ct) =>
{
    var ok = await db.Database.SqlQueryRaw<int>("SELECT 1").ToListAsync(ct);
    return ok is [1] ? Results.Ok(new { status = "ready" }) : Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
}).AllowAnonymous();

app.Run();
