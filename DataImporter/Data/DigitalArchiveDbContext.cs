using DigitalArchive.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataImporter.Data;

public class DigitalArchiveDbContext : DbContext
{
    public DbSet<Organization> Organizations { get; set; }
    public DbSet<DocumentType> DocumentTypes { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Personnel> Personnel { get; set; }
    public DbSet<Document> Documents { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost;Database=DigitalArchive;User Id=sa;Password=Y@sin091222910522;TrustServerCertificate=True;");
    }
}