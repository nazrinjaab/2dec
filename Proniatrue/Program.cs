using Microsoft.EntityFrameworkCore;
using Proniatrue.DAL;
//using Proniatrue.Services;

namespace Proniatrue
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
           
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(option=>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
            });

            //builder.Services.AddScoped<IEmailService, TestService>();
            //builder.Services.AddSingleton<EmailService>();
            //builder.Services.AddTransient<EmailService>();

            var app = builder.Build();
            app.UseStaticFiles();
            app.MapControllerRoute(
               "area",
               "{area:exists}/{controller=home}/{action=index}/{id?}"
               );
            app.MapControllerRoute(
                "default",
                "{controller=home}/{action=index}/{id?}"
                );

            app.Run();
        }
    }
}
