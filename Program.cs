using Login.Context;
using NoteEditor.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

namespace Login
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Build configuration from appsettings.json so we can create a context manually if needed
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration configuration = builder.Build();

            // Example: create context directly with IConfiguration for migrations or ad-hoc operations
            // using var context = new MyContext(configuration);

            // Build a generic host so we can use configuration and DI.
            var host = Host.CreateDefaultBuilder()
                .ConfigureAppConfiguration((context, config) =>
                {
                    config.AddConfiguration(configuration);
                })
                .ConfigureServices((context, services) =>
                {
                    var conn = context.Configuration.GetConnectionString("DefaultConnection");
                    services.AddDbContext<MyContext>(options => options.UseSqlServer(conn));

                    // Register forms if you want DI for forms (optional)
                    services.AddTransient<LoginForm>();
                })
                .Build();

            // Apply migrations at startup (safe for dev/local). Wrap in try/catch to avoid crashing UI on DB errors.
            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var ctx = services.GetRequiredService<MyContext>();
                    ctx.Database.Migrate();
                }
                catch (Exception ex)
                {
                    // Log or handle migration failure. For now, swallow to allow UI to show an error message.
                    // Consider using a logger (Serilog) to record this exception.
                    System.Diagnostics.Debug.WriteLine("Database migration failed: " + ex.Message);
                }
            }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Resolve LoginForm from DI so its dependencies can be injected if needed.
            using (var scope = host.Services.CreateScope())
            {
                var loginForm = scope.ServiceProvider.GetRequiredService<LoginForm>();
                Application.Run(loginForm);
            }
        }
    }
}