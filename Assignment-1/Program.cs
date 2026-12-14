using Assignment_1.Middlewares;

namespace Assignment_1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            // Inline Middlewares
            app.Use(async (context, next) =>
            {
                Console.WriteLine($"Hello");
                await next(context);
                Console.WriteLine($"Bye");
            });

            app.UseMiddleware<RequestTimingMiddleware>();
            app.Map("/admin", branch =>
            {
                branch.Run(context => context.Response.WriteAsync("Admin branch"));
            });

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
