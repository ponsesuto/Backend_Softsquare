using Microsoft.EntityFrameworkCore;
using PharmacyApi.Models;

namespace PharmacyApi;

public class PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : DbContext(options)
{
    public DbSet<Medicine> Medicines => Set<Medicine>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Medicine>()
            .HasOne(medicine => medicine.Pharmacist)
            .WithMany(user => user.Medicines)
            .HasForeignKey(medicine => medicine.RelatedUserId);
    }
}
