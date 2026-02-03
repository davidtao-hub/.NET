using JiDingChanYeYuan.Application.Services.MachineService;
using JiDingChanYeYuan.Application.Services.PartBorrowService;
using JiDingChanYeYuan.Application.Services.PartDamageService;
using JiDingChanYeYuan.Application.Services.PermissionService;
using JiDingChanYeYuan.Application.Services.ReservationService;
using JiDingChanYeYuan.Application.Services.RestorationService;
using JiDingChanYeYuan.Config.ModuleConfig;
using JiDingChanYeYuan.DoMain.Interface;
using JiDingChanYeYuan.Infrastructure.Data;
using JiDingChanYeYuan.Infrastructure.Repositories;

using System.Text.Json.Serialization;
using Microsoft.Extensions.FileProviders;

namespace JiDingChanYeYuan
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                });

            // 1. 添加 CORS 策略，允许前端跨域请求
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            // Add services to the container.
            builder.Services.AddAuthorization(options =>
            {
                // 定义“仅限管理员”策略
                options.AddPolicy("AdminOnly", policy =>
                    policy.RequireRole("管理员")      // 要求 Role 声明为 "管理员"
                          .RequireClaim("Status", "启用")); // 要求 Status 声明为 "启用"
            });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.Configure<DbSettings>(builder.Configuration.GetSection("DB"));
            builder.Services.AddScoped<MyDbContext>();
            builder.Services.AddScoped<IMachineRepository, MachineRepository> ();
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository> ();
            builder.Services.AddScoped<IMachineAppService, MachineAppService> ();
            builder.Services.AddScoped<IReservationRepository, ReservationRepository> ();
            builder.Services.AddScoped<IReservationAppService, ReservationAppService> ();
            builder.Services.AddScoped<IRestorationRepository, RestorationRepository> ();
            builder.Services.AddScoped<IRestorationAppService, RestorationAppService> ();
            builder.Services.AddScoped<IPermissionRepository, PermissionRepository> ();
            builder.Services.AddScoped<IPermissionService, PermissionService> ();
            builder.Services.AddScoped<IPartBorrowRepository, PartBorrowRepository> ();
            builder.Services.AddScoped<IPartBorrowService, PartBorrowService> ();
            builder.Services.AddScoped<IPartDamageRepository, PartDamageRepository> ();
            builder.Services.AddScoped<IPartDamageService, PartDamageService> ();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // 2. 启用 CORS
            app.UseCors("AllowAll");

            // 3. 配置静态文件中间件
            // 优先支持 wwwroot 文件夹（默认）
            app.UseDefaultFiles();
            app.UseStaticFiles();
            using (var scope = app.Services.CreateScope()) // 创建服务作用域
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<MyDbContext>(); // 获取上下文实例
                dbContext.Database.EnsureCreated(); // 检查并创建数据库/表结构
            }

            // 如果还需要支持原来的 Html 文件夹，可以保留以下配置（可选）
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(
                    Path.Combine(builder.Environment.ContentRootPath, "Html")),
                RequestPath = "/old-html"
            });

            app.UseAuthorization();
            app.MapControllers();
            // 添加一个根路径的路由，重定向到你的页面
            app.MapGet("/", async context =>
            {
                // 重定向到你的首页
                context.Response.Redirect("/index.html");
            });
            app.Run();
        }
    }
}
