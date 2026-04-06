using DiaryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DiaryApp.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
            
        }

        public DbSet<DiaryEntry> DiaryEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DiaryEntry>().HasData(
                new DiaryEntry
                {
                    Id = 1,
                    Title = "My First Diary Entry",
                    Content = "Today I started my new diary app project. I'm excited to see how it turns out!",
                    CreateTime = DateTime.Now
                },
                new DiaryEntry
                {
                    Id = 2,
                    Title = "Went Running",
                    Content = "Went Running with my friends.",
                    CreateTime = DateTime.Now
                },
                new DiaryEntry
                {
                    Id = 3,
                    Title = "Had a Great Day",
                    Content = "Had a great day with my family.",
                    CreateTime = DateTime.Now
                }
            );
        }


        // Four steps to add a table
        // 1. Create a model class
        // 2. Add a DbSet property to the ApplicationDBContext class
        // 3. add-migration ApplicationDBContext
        // 4. Update the database
    }
}
