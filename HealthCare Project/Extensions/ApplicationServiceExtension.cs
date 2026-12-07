using HealthCare_Project.Data;
using HealthCare_Project.Data.Interceptors;
using HealthCare_Project.Entites;
using HealthCare_Project.Helper;
using HealthCare_Project.Middlewares;
using HealthCare_Project.Repositories;
using HealthCare_Project.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace HealthCare_Project.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOpenApi();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultSqlConnection"))
                   .AddInterceptors(new SoftDeleteInterceptor(), new CreatedAtInterceptor()));

            //Add AutoMapper
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<DoctorProfile>();
                cfg.AddProfile<PatientProfile>();
                cfg.AddProfile<AppointmentProfile>();
            });

            #region Repository and Services
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IPatientService, PatientService>();
            #endregion

            #region Middlewares
            services.AddTransient<RequestIdHeaderMiddleware>();
            #endregion

            #region Session 6
            services.AddDbContext<AuthenticationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("AuthenticationConnection")));

            services.AddIdentity<ApplicationUser, IdentityRole>()
                    .AddEntityFrameworkStores<AuthenticationDbContext>()
                    .AddDefaultTokenProviders();
            
            #endregion
            return services;
        }
    }
}
