using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.IO;
using Windows.Storage;
using Windows.UI;

namespace PracticeWork7
{
    public class AppDbContext : DbContext
    {
        public DbSet<ClothingItem> Clothes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Шлях до БД у локальній папці застосунку
            string dbPath = Path.Combine(ApplicationData.Current.LocalFolder.Path, "practice7.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }
}