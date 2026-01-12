using System;
using Microsoft.Extensions.Configuration;
using Login.Context;
using Login.Data;

namespace SeedRunner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
                .AddEnvironmentVariables();

            var configuration = builder.Build();
            var conn = configuration.GetConnectionString("NotesDb");

            var optionsBuilder = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<MyContext>();
            optionsBuilder.UseSqlServer(conn);

            using (var ctx = new MyContext(optionsBuilder.Options))
            {
                Console.WriteLine("Running seed...");
                SeedData.Initialize(ctx);
                Console.WriteLine("Seed complete.");
            }
        }
    }
}
