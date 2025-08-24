using EmpManager.MongoDB.DBContext;
using EmpManager.MongoDB.Service;
using FinalPRN221.Extensions;
using FinalPRN221.Models;
using FinalPRN221.MongoDb.services;
using FinalPRN221.SignalR;
using FinalPRN221.UnSplash;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Sinks.MSSqlServer;
using System.Collections.ObjectModel;
using System.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
// Thêm DbContext identity
builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<FinalPRN221.Contexts.LogDBContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDBContext>()// là hàm mở rộng để đăng kí các class sẽ implêmnent interface như  IUserStore,IEmailStore ..vv
    .AddDefaultTokenProviders()
    .AddDefaultUI();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});
// Cấu hình Serilog để sử dụng bảng mặc định `Logs`
Serilog.Log.Logger = new LoggerConfiguration()
    .WriteTo.MSSqlServer(
        connectionString: connectionString,
        sinkOptions: new MSSqlServerSinkOptions
        {
            TableName = "Logs",  // 📌 Đúng với bảng mặc định của Serilog
            AutoCreateSqlTable = true // 📌 Cho phép Serilog tự tạo bảng nếu chưa có
        }
    )
    .CreateLogger();

builder.Host.UseSerilog(); // Đặt Serilog làm logger mặc định

// Thêm services MVC
builder.Services.AddControllersWithViews();
//cau hinh Mongodb
builder.Services.AddSingleton<MongoDBContext>();
builder.Services.AddSingleton<ChatService>();
builder.Services.AddSingleton<IAvatarServices, AvatarServices>();
//them signalr
builder.Services.AddAuthentication() // cai nay va cai duoi dung de signalr gưi message den
    .AddCookie()
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
    }
    )
     .AddFacebook(options =>
     {
         options.AppId = builder.Configuration["Authentication:Facebook:AppId"];
         options.AppSecret = builder.Configuration["Authentication:Facebook:AppSecret"];
     });
;                    //user xac dinh dua tren username cua bang aspnetuser cua
builder.Services.AddAuthorization(); // identiy
builder.Services.AddSignalR(); // Đăng ký SignalR
//UnSplash API
builder.Services.AddHttpClient<IUnSplashService, UnSplashService>();

var app = builder.Build();
//tao role cho bang identityrole
var scope = app.Services.CreateScope();
await GenerateRoles.EnsureRoles(scope.ServiceProvider);
app.UseStaticFiles();
app.UseRouting();
// Cấu hình Middleware
app.UseAuthentication();
app.UseAuthorization();
app.MapHub<ChatHub>("/chatHub");

app.MapRazorPages(); // su dung trang authen mac dinh cua identity
app.MapDefaultControllerRoute();
app.MapGet("/", async context =>
{
    context.Response.Redirect("/Home/Index"); // Điều hướng đến trang chủ
});

app.Run();