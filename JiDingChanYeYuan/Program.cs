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

namespace JiDingChanYeYuan
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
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

            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
