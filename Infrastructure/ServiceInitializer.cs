using AuthenticationAPI.Data;
using AuthenticationAPI.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace AuthenticationAPI.Infrastructure
{
    public static class ServiceInitializer
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<AppDbContext>();
            // Register Services
            services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ITokenService, TokenService>();
            // Configure Authorization
            services.AddAuthorizationBuilder().AddPolicy("RequireAdminRole", policy => policy.RequireRole("Administrator"));
            return services;
        }

        public static IApplicationBuilder UseApplicationMiddleware(
            this IApplicationBuilder app,
            IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            return app;
        }
    }
}