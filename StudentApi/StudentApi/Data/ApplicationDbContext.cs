using Microsoft.EntityFrameworkCore;
using StudentApi.Models;

namespace StudentApi.Data
{
    // DbContext is the bridge between your C# models and the PostgreSQL database.
    // It tracks entities, builds queries, and sends them to the database provider.
    public class ApplicationDbContext : DbContext
    {
        // Constructor that receives options (e.g., connection string, provider).
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet represents a table in the database.
        // "Students" will be the table name by default (pluralized from Student).
        public DbSet<Student> Students { get; set; } = null!;

        // Optional: override OnModelCreating if you want custom table/column mapping.
        // protected override void OnModelCreating(ModelBuilder modelBuilder)
        // {
        //     base.OnModelCreating(modelBuilder);
        // }
    }
}