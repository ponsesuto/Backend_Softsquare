using PharmacyApi.Models;

namespace PharmacyApi;

public static class SeedData
{
    public static void Initialize(PharmacyDbContext db)
    {
        if (db.Users.Any())
        {
            return;
        }

        var users = new[]
        {
            new User { Id = 1, FullName = "Narin Chaiyasit", Email = "narin@pharmacy.local" },
            new User { Id = 2, FullName = "Mali Rattanaporn", Email = "mali@pharmacy.local" },
            new User { Id = 3, FullName = "Krit Sombat", Email = "krit@pharmacy.local" }
        };

        db.Users.AddRange(users);
        db.Medicines.AddRange(
            new Medicine
            {
                Name = "Paracetamol 500mg",
                Description = "Pain and fever relief tablets",
                Status = "Available",
                Type = "Pain relief",
                Price = 35,
                Quantity = 120,
                RelatedUserId = 1,
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new Medicine
            {
                Name = "Cetirizine 10mg",
                Description = "Antihistamine for allergy symptoms",
                Status = "Low stock",
                Type = "Allergy",
                Price = 48,
                Quantity = 12,
                RelatedUserId = 2,
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            },
            new Medicine
            {
                Name = "Oral Rehydration Salts",
                Description = "Electrolyte replacement sachets",
                Status = "Out of stock",
                Type = "Digestive care",
                Price = 15,
                Quantity = 0,
                RelatedUserId = 3,
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            });

        db.SaveChanges();
    }
}
