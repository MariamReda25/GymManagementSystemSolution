using GymManagementSystem.Contexts;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Repositries;
using GymManagementSystem.Services;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.PlanVMs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register needed Services

            // 1.Add services to the container.
            //builder.Services.AddControllersWithViews(options =>
            //{
            //    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            //});

            builder.Services.AddControllersWithViews();
            // builder.Services.AddScoped<PlanRepository>()
            // when need object from class:IPlanRepository use PlanRepository
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMemebershipRepository, MembershipRepository>();

            builder.Services.AddScoped<IPlanService, PlanService>();

            // Special Registering:
            // Most of Applications use it "Internally has scoped lifetime"
            builder.Services.AddDbContext<GymContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });


            var app = builder.Build();


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
