using System.IO;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProjektUndAufgabenManager.Models;

namespace ProjektUndAufgabenManager.Data;

public class AppDbContext : DbContext
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var connectionString = LoadConnectionString();
            optionsBuilder.UseMySql(
                connectionString,
                new MySqlServerVersion(new Version(8, 0, 0)),
                mySqlOptions => mySqlOptions.EnableRetryOnFailure()
            );
        }
    }

    private static string LoadConnectionString()
    {
        var configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.local.json");
        if (!File.Exists(configPath))
        {
            configPath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.local.json");
        }

        if (!File.Exists(configPath))
        {
            throw new InvalidOperationException(
                "Die lokale Konfigurationsdatei 'appsettings.local.json' wurde nicht gefunden. " +
                "Bitte erstellen Sie diese anhand von 'appsettings.example.json'."
            );
        }

        using var doc = JsonDocument.Parse(File.ReadAllText(configPath));
        var connStr = doc.RootElement
            .GetProperty("ConnectionStrings")
            .GetProperty("DefaultConnection")
            .GetString();

        if (string.IsNullOrWhiteSpace(connStr))
        {
            throw new InvalidOperationException("Der Connection String 'DefaultConnection' in 'appsettings.local.json' ist leer.");
        }

        return connStr;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Kategorie: Name ist Unique (Konzeption.md)
        modelBuilder.Entity<Category>()
            .HasIndex(c => c.Name)
            .IsUnique();

        // 2. Kategorie -> Projekte (1:n) mit Restrict
        // Eine Kategorie darf erst gelöscht werden, wenn ihr keine Projekte mehr zugeordnet sind.
        modelBuilder.Entity<Category>()
            .HasMany(c => c.Projects)
            .WithOne(p => p.Category)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // 3. Projekt -> Aufgaben (1:n) mit Cascade
        // Beim Löschen eines Projekts werden alle verknüpften Aufgaben automatisch kaskadierend gelöscht.
        modelBuilder.Entity<Project>()
            .HasMany(p => p.Tasks)
            .WithOne(t => t.Project)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
