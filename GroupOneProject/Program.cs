using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.Persistence;
using GroupOneProject.Service;
using GroupOneProject.Service.Authentication;

namespace GroupOneProject;

public class Program
{
    public static void NotMain(string[] args)
    {
        DbInitializer.InitializeDatabase();
        DbSeeder.Seed();

        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();

        // Students
        builder.Services.AddSingleton<IStudentService, StudentServiceSqlite>();

        // Organizations & OrgMembers
        builder.Services.AddSingleton<IOrganizationService, OrganizationServiceSqlite>();
        
        builder.Services.AddSingleton<IOrgMemberService, OrgMemberServiceSqlite>();

        // Authentication
        builder.Services.AddSingleton<IAuthenticationService, AuthenticationService>();

        // Participation
        builder.Services.AddSingleton<ParticipationRecordServiceSqlite>();

        builder.Services.AddSingleton<IParticipationService>(
            provider => provider.GetRequiredService<ParticipationRecordServiceSqlite>());

        builder.Services.AddSingleton<IStudentDashboardService>(
            provider => provider.GetRequiredService<ParticipationRecordServiceSqlite>());

        // Events and Activities
        builder.Services.AddSingleton<EventServiceSqlite>();

        builder.Services.AddSingleton<IEventManager>(
            provider => provider.GetRequiredService<EventServiceSqlite>());

        builder.Services.AddSingleton<IActivityManager>(
            provider => provider.GetRequiredService<EventServiceSqlite>());

        // Rewards
        // builder.Services.AddSingleton<IRewardService, RewardServiceSqlite>();
        
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("ReactFrontend", policy =>
            {
                policy.WithOrigins("http://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        var app = builder.Build();
        
        app.UseCors("ReactFrontend");

        app.MapControllers();

        app.Run();
        
    }
}