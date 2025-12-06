using DIDemo.Services;

namespace DIDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddTransient<ITransientService, TransientService>();
            Console.WriteLine("? TRANSIENT registered: ITransientService");

            // SCOPED - One instance per request
            builder.Services.AddScoped<IScopedService, ScopedService>();
            Console.WriteLine("? SCOPED registered: IScopedService");

            // SINGLETON - One instance for entire app
            builder.Services.AddSingleton<ISingletonService, SingletonService>();
            Console.WriteLine("? SINGLETON registered: ISingletonService");
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
