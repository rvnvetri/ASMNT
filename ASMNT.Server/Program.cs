
using ASMNT.Dtos;
using ASMNT.Server.Entities;
using ASMNT.Server.Models;
using ASMNT.Server.Repositories;
using ASMNT.Server.Services;
using ASMNT.Server.Services.Admin;
using ASMNT.Server.Services.Staff;
using ASMNT.Server.Services.Student;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


var connectionString = builder.Configuration.GetConnectionString("ApplicationDbContextConnection") ?? throw new InvalidOperationException("Connection string 'ApplicationDbContextConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<TwilioOptions>(builder.Configuration.GetSection("Twilio"));

// Read JWT settings
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = true;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuerSigningKey = true
    };
});

//builder.Services.AddAuthorization();
//builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
//    .AddEntityFrameworkStores<ApplicationDbContext>();


builder.Services.AddControllersWithViews().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.PropertyNamingPolicy = null;
    o.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
});
builder.Services.AddScoped<IMailService, MailService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IStaffService, StaffService>();

builder.Services.AddScoped<IUniversityInfoRepository, UniversityInfoRepository>();
builder.Services.AddScoped<IVwAdminDashboardRepository, VwAdminDashboardRepository>();
builder.Services.AddScoped<IVwStudentDashboardRepository, VwStudentDashboardRepository>();
builder.Services.AddScoped<IVwStaffDashboardRepository, VwStaffDashboardRepository>();
builder.Services.AddScoped<ISpecialitiesInfoRepository, SpecialitiesInfoRepository>();
builder.Services.AddScoped<IEpaInfoRepository, EpaInfoRepository>();
builder.Services.AddScoped<IOtpTransInfoRepository, OtpTransInfoRepository>();
builder.Services.AddScoped<IVwPerformanceListByUniversityRepository, VwPerformanceListByUniversityRepository>();
builder.Services.AddScoped<IAssessmentEntryInfoRepository, AssessmentEntryInfoRepository>();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IInMemoryOtpService, InMemoryOtpService>();
builder.Services.AddScoped<ISmsSender, SnsSmsSender>();


builder.Services.AddAuthorization();
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("https://smcassessment.com/", 
            "http://34.199.34.15", 
            "http://ec2-34-199-34-15.compute-1.amazonaws.com",
            "http://localhost:5173", 
            "https://d2zdhjslqx2fr5.cloudfront.net", "capacitor://localhost", "http://localhost", "https://localhost"
            )
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddSpaStaticFiles(configuration =>
{
    configuration.RootPath = "dist/Assmnt";
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAWSLambdaHosting(LambdaEventSource.RestApi);
var app = builder.Build();

app.UseDefaultFiles(); //Addde by vetri
app.UseStaticFiles(); // Added by vetri
app.UseHsts();
//app.MapIdentityApi<ApplicationUser>(); // Added by Vetri This is for call identity app


app.UseCors("AllowReactApp");
app.UseAuthentication();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UsePathBase("/");
app.UseRouting();
//app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/test", () => "API is works");
app.MapGet("/cors-test", () => "CORS works").RequireCors("AllowReactApp");


//app.UseSpa(spa =>
//{
//    spa.Options.SourcePath = "dist/Assmnt"; // Same as RootPath
//});

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
    foreach (var endpoint in endpoints.DataSources.SelectMany(ds => ds.Endpoints))
    {
        Console.WriteLine($"Endpoint: {endpoint.DisplayName}");
    }
});

app.Run();
