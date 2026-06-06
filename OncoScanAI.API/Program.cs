using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OncoScanAI.API.Data;
using OncoScanAI.API.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddFilter("Default", LogLevel.Error);
builder.Logging.AddFilter("Microsoft", LogLevel.Error);
builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Error);
builder.Logging.AddFilter("OncoScanAI.API.HttpLogging", LogLevel.Information);

// ================= 1. تعديل الـ CORS (إضافة اللينك بتاع زميلك) =================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVercelApp",
        policy =>
        {
            policy.WithOrigins("https://med-ai-v2-7gcx.vercel.app") // لينك الفرونت إند
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// ================= Controllers =================
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

// ================= Swagger =================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter: Bearer {your token}"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// ================= Database =================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ================= JWT CONFIG =================
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// ================= SERVICES =================
builder.Services.AddHttpClient<AIService>();
builder.Services.AddScoped<JwtService>();

var app = builder.Build();
var httpLogger = app.Services
    .GetRequiredService<ILoggerFactory>()
    .CreateLogger("OncoScanAI.API.HttpLogging");

app.Use(async (context, next) =>
{
    var startedAt = DateTime.UtcNow;
    var request = context.Request;

    httpLogger.LogInformation(
        "Request {Method} {Path}{QueryString}",
        request.Method,
        request.Path,
        request.QueryString);

    try
    {
        await next();

        httpLogger.LogInformation(
            "Response {Method} {Path}{QueryString} => {StatusCode} in {ElapsedMilliseconds}ms",
            request.Method,
            request.Path,
            request.QueryString,
            context.Response.StatusCode,
            (DateTime.UtcNow - startedAt).TotalMilliseconds);
    }
    catch (Exception ex)
    {
        httpLogger.LogError(
            ex,
            "Error {Method} {Path}{QueryString} after {ElapsedMilliseconds}ms",
            request.Method,
            request.Path,
            request.QueryString,
            (DateTime.UtcNow - startedAt).TotalMilliseconds);

        throw;
    }
});

// ================= 2. تعديل الـ Middleware (تشغيل السواجر على السيرفر) =================
// شيلنا شرط if (app.Environment.IsDevelopment()) عشان يفتح معاك على SmarterASP
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "OncoScanAI API V1");
    // لو عايز السواجر يفتح أول ما تفتح لينك الموقع مباشرة (بدون /swagger) فعل السطر الجاي:
    // c.RoutePrefix = string.Empty; 
});

app.UseDeveloperExceptionPage();
app.UseHttpsRedirection();

// تفعيل الـ CORS قبل الـ Authentication
app.UseCors("AllowVercelApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.UseStaticFiles();
app.Run();
