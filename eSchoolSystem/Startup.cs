using eSchoolSystem.Authorization;
using eSchoolSystem.CustomValidation;
using eSchoolSystem.Data;
using eSchoolSystem.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

namespace eSchoolSystem
{
    public class Startup
    {
        private readonly IConfiguration _configuration;
        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            //services.AddDbContext<SMSDBContext>(option =>
            //    option.UseSqlServer(_configuration.GetConnectionString("DefaultConnection")));

            services.AddDbContext<SMSDBContext>(options =>
    options.UseSqlServer(
        _configuration.GetConnectionString("DefaultConnection"),
        sqlServerOptionsAction: sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
        }));
            services.AddScoped<RolePermissionAuthorizationFilter>();
            services.AddControllersWithViews(options =>
                options.Filters.AddService<RolePermissionAuthorizationFilter>());
            services.AddDataProtection();
            services.AddScoped<UserService>();
            services.AddScoped<IDropdownService, DropdownService>();
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<IResultModuleService, ResultModuleService>();
            services.AddScoped<AppInfoService>();
            services.AddAuthentication("MyCookieAuth")
                .AddCookie("MyCookieAuth", options =>
                {
                    options.LoginPath = "/Account/Index";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                });
            services.AddAuthorization();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                // MOVE THIS TO THE TOP
                endpoints.MapControllerRoute(
                     name: "areas",
                     pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                // THIS MUST BE SECOND
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Account}/{action=Index}/{id?}");
            });
            //app.UseMvc(endpoints =>
            //{
            //    endpoints.MapRoute(
            //      name: "areas",
            //      template: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
            //    );
            //});
        }
    }
}

