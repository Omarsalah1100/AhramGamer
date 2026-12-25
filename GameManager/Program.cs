using GameManager.BLL;
using GameManager.DAL;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<clsUserData>();
builder.Services.AddScoped<clsUser>();
builder.Services.AddScoped<clsGameData>();
builder.Services.AddScoped<clsGame>();
builder.Services.AddScoped<clsSaleData>();
builder.Services.AddScoped<clsSale>();
builder.Services.AddScoped<clsActivityLogData>();
builder.Services.AddScoped<clsActivityLog>();
builder.Services.AddScoped<clsSettingsData>();
builder.Services.AddScoped<clsSettings>();
builder.Services.AddScoped<clsBackupData>();
builder.Services.AddScoped<clsBackup>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login/login.html";
        options.AccessDeniedPath = "/login/login.html";
        options.Cookie.Name = "AhramGameAuth";
        options.ExpireTimeSpan = TimeSpan.FromHours(12);
    });

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();