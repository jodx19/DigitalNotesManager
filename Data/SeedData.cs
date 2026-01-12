using System;
using System.Linq;
using Login.Context;
using Login.Model;
using NoteEditor.Models;

namespace Login.Data
{
    public static class SeedData
    {
        public static void Initialize(MyContext context)
        {
            // Ensure database exists
            context.Database.EnsureCreated();

            // Seed categories (idempotent)
            if (!context.Categories.Any())
            {
                var cats = new[] {
                    new Category { CategoryName = "All Categories" },
                    new Category { CategoryName = "General" },
                    new Category { CategoryName = "Work" },
                    new Category { CategoryName = "Personal" }
                };
                context.Categories.AddRange(cats);
                context.SaveChanges();
            }

            // Seed a default user
            if (!context.Users.Any())
            {
                var user = new User
                {
                    Username = "admin",
                    Password = "admin"
                };
                context.Users.Add(user);
                context.SaveChanges();

                // Seed a sample note for the new user
                if (!context.Notes.Any())
                {
                    var note = new Note
                    {
                        Title = "Welcome to Notes Manager",
                        Content = "This is a seeded note. Edit or remove it.",
                        Category = "General",
                        CreationDate = DateTime.UtcNow,
                        ReminderDate = DateTime.UtcNow.AddDays(7),
                        UserID = user.UserId
                    };
                    context.Notes.Add(note);
                    context.SaveChanges();
                }
            }
        }
    }
}
