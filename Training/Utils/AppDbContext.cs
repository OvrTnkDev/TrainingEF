using System;
using Microsoft.EntityFrameworkCore;

namespace Training.Utils;

public class AppDbContext : DbContext
{
    public DbSet<Contatti> Contacts { get; set; } = null;
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string connectionString = "Server=localhost;Port=3306;Database=Rubrica;User=root;Password=;";
        optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Contatti>()
            .HasKey(c => c.Id); // definisce la chiave primaria
    }
}