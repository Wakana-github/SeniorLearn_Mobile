using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SeniorLearnWebApi.Areas.Identity.Data;
using MongoDB.Driver;
using SeniorLearnWebApi.Data;
using SeniorLearnWebApi.Services;

namespace SeniorLearnWebApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var connectionString = builder.Configuration.GetConnectionString("SeniorLearnWebApiIdentityDbContextConnection") ?? throw new InvalidOperationException("Connection string 'SeniorLearnWebApiIdentityDbContextConnection' not found.");;

        builder.Services.AddDbContext<SeniorLearnWebApiIdentityDbContext>(options => 
        options.UseSqlite(connectionString));

        builder.Services.AddDefaultIdentity<IdentityUser>(
        options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
}
    )
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<SeniorLearnWebApiIdentityDbContext>();

//MongoDB connection setting

string? mongoConnectionString=null;

if (builder.Environment.IsProduction())
{
    mongoConnectionString =
        Environment.GetEnvironmentVariable(
            "AZURE_COSMOS_CONNECTIONSTRING");
}
else
{
    mongoConnectionString =
        builder.Configuration["MongoDb:ConnectionString"];
}

if (mongoConnectionString == null)
            {
                throw new InvalidOperationException("Default connection string not found!");
            }


var mongoDatabaseName = 
builder.Configuration["MongoDb:DatabaseName"];

builder.Services.AddSingleton<IMongoClient, MongoClient>((sp) =>
    new MongoClient(mongoConnectionString)
);

// MongoDB Database
builder.Services.AddSingleton<IMongoDatabase>(sp =>
    sp.GetRequiredService<IMongoClient>()
        .GetDatabase(
            builder.Configuration["MongoDb:DatabaseName"]));

    //Add services
    builder.Services.AddScoped<MemberRepository>();
    builder.Services.AddScoped<CourseService>();
    builder.Services.AddScoped<ClassService>();
    // builder.Services.AddScoped<OrganisaitonRepository>();
    
    // builder.Services.AddScoped<EnrollmentService>();



        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}
