
using DonatingmedicineDAL.Data.Context;
using DonatingmedicineDAL.Data.DataSeeding;
using DonatingmedicineDAL.Reposotories.Classes;
using DonatingmedicineDAL.Reposotories.interfaces;
using Microsoft.EntityFrameworkCore;


namespace DonatingmedicinePL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();


            builder.Services.AddDbContext<DonatingmedicineDBContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            var app = builder.Build();

            #region Dataseed

            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DonatingmedicineDBContext>();

            var PendingMigrations = dbContext.Database.GetPendingMigrations();

            if (PendingMigrations?.Any() ?? false)
            {
                dbContext.Database.Migrate();
            }
        
            DonatingmedicineDBContextSeeding.SeedData(dbContext, app.Environment.ContentRootPath);

            #endregion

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
