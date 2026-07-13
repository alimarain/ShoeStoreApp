using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    // This establishes a tracking connection to a table that will be created named "Shoes"
    public DbSet<Shoe> Shoes { get; set; }
    public DbSet<Category> Categories { get; set; } // Added this line!

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // This is your Connection String. It tells EF Core exactly how to find your SSMS database.
        // Server=. means look at your local machine.
        // Database=ShoeStoreDB targets the database container we created in Step 1.
        // Trusted_Connection=True tells SQL Server to use your Windows account to login safely.
        optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=ShoeStoreDB;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}