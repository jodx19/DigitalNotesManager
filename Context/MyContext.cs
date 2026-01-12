using Login.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NoteEditor.Models;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Login.Context
{
    public class MyContext : DbContext
    {
        private readonly IConfiguration? _configuration;

        // 1. مشيد فارغ (ضروري لبعض أدوات الـ Entity Framework)
        public MyContext() { }

        // 2. مشيد لاستخدامه مع Dependency Injection (في ملف Program.cs أو Startup.cs)
        [ActivatorUtilitiesConstructor]
        public MyContext(DbContextOptions<MyContext> options) : base(options) { }

        // 3. مشيد يسمح بتمرير الـ Configuration يدوياً إذا لزم الأمر
        public MyContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // إذا كان قد تم إعداد الخيارات بالفعل (مثلاً من Program.cs)، لا تفعل شيئاً
            if (optionsBuilder.IsConfigured)
                return;

            // محاولة الحصول على نص الاتصال من ملف appsettings.json
            var conn = _configuration?.GetConnectionString("DefaultConnection");

            if (!string.IsNullOrEmpty(conn))
            {
                // استخدام السلسلة القادمة من الإعدادات مع تفعيل خاصية معالجة فشل الاتصال المؤقت
                optionsBuilder.UseSqlServer(conn, sqlOptions =>
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null));
            }
            else
            {
                // Fallback: في حال فشل الوصول لملف الإعدادات، نستخدم السلسلة الاحتياطية
                // تأكدنا هنا من استخدام متغير 'fallback' وليس 'conn'
                string fallback = "Server=(localdb)\\MSSQLLocalDB;Database=DigitalNotesDb;Trusted_Connection=True;MultipleActiveResultSets=true";
                optionsBuilder.UseSqlServer(fallback, sqlOptions =>
                    sqlOptions.EnableRetryOnFailure());
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // يمكنك هنا إضافة أي Configuration إضافية للجداول إذا أردت
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();
        }

        // الجداول (DbSets)
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Note> Notes { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
    }
}