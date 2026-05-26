using Microsoft.EntityFrameworkCore;
using PharmacyApi;
using PharmacyApi.Dtos;
using PharmacyApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PharmacyDbContext>(options =>
    options.UseInMemoryDatabase("PharmacyStore"));
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularApp", policy =>
        policy.AllowAnyHeader()
            .AllowAnyMethod()
            .WithOrigins("http://localhost:4200"));
});
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AngularApp");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PharmacyDbContext>();
    SeedData.Initialize(db);
}

app.MapGet("/api/items", async (PharmacyDbContext db) =>
    await db.Medicines
        .Include(medicine => medicine.Pharmacist)
        .OrderByDescending(medicine => medicine.CreatedAt)
        .Select(medicine => medicine.ToResponse())
        .ToListAsync());

app.MapGet("/api/items/{id:int}", async (int id, PharmacyDbContext db) =>
{
    var medicine = await db.Medicines
        .Include(item => item.Pharmacist)
        .FirstOrDefaultAsync(item => item.Id == id);

    return medicine is null ? Results.NotFound() : Results.Ok(medicine.ToResponse());
});

app.MapPost("/api/items", async (MedicineRequest request, PharmacyDbContext db) =>
{
    var validation = await ValidateMedicineRequest(request, db);
    if (validation is not null)
    {
        return validation;
    }

    var medicine = new Medicine
    {
        Name = request.Name.Trim(),
        Description = request.Description.Trim(),
        Status = request.Status.Trim(),
        Type = request.Type.Trim(),
        Price = request.Price,
        Quantity = request.Quantity,
        RelatedUserId = request.RelatedUserId,
        CreatedAt = DateTime.UtcNow
    };

    db.Medicines.Add(medicine);
    await db.SaveChangesAsync();

    var saved = await db.Medicines
        .Include(item => item.Pharmacist)
        .FirstAsync(item => item.Id == medicine.Id);

    return Results.Created($"/api/items/{medicine.Id}", saved.ToResponse());
});

app.MapPut("/api/items/{id:int}", async (int id, MedicineRequest request, PharmacyDbContext db) =>
{
    var validation = await ValidateMedicineRequest(request, db);
    if (validation is not null)
    {
        return validation;
    }

    var medicine = await db.Medicines.FindAsync(id);
    if (medicine is null)
    {
        return Results.NotFound();
    }

    medicine.Name = request.Name.Trim();
    medicine.Description = request.Description.Trim();
    medicine.Status = request.Status.Trim();
    medicine.Type = request.Type.Trim();
    medicine.Price = request.Price;
    medicine.Quantity = request.Quantity;
    medicine.RelatedUserId = request.RelatedUserId;

    await db.SaveChangesAsync();

    var updated = await db.Medicines
        .Include(item => item.Pharmacist)
        .FirstAsync(item => item.Id == medicine.Id);

    return Results.Ok(updated.ToResponse());
});

app.MapDelete("/api/items/{id:int}", async (int id, PharmacyDbContext db) =>
{
    var medicine = await db.Medicines.FindAsync(id);
    if (medicine is null)
    {
        return Results.NotFound();
    }

    db.Medicines.Remove(medicine);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapGet("/api/users", async (PharmacyDbContext db) =>
    await db.Users
        .OrderBy(user => user.FullName)
        .Select(user => new UserResponse(user.Id, user.FullName, user.Email))
        .ToListAsync());

app.MapGet("/api/dashboard/summary", async (PharmacyDbContext db) =>
{
    var medicines = await db.Medicines.ToListAsync();
    var summary = new DashboardSummaryResponse(
        medicines.Count,
        medicines.Count(medicine => medicine.Status == "Available"),
        medicines.Count(medicine => medicine.Status == "Low stock"),
        medicines.Count(medicine => medicine.Status == "Out of stock"),
        medicines.Sum(medicine => medicine.Quantity * medicine.Price),
        medicines
            .GroupBy(medicine => medicine.Type)
            .Select(group => new CategoryCountResponse(group.Key, group.Count()))
            .OrderBy(item => item.Type)
            .ToList());

    return Results.Ok(summary);
});

app.Run();

static async Task<IResult?> ValidateMedicineRequest(MedicineRequest request, PharmacyDbContext db)
{
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest(new { message = "Medicine name is required." });
    }

    if (string.IsNullOrWhiteSpace(request.Status))
    {
        return Results.BadRequest(new { message = "Status is required." });
    }

    if (string.IsNullOrWhiteSpace(request.Type))
    {
        return Results.BadRequest(new { message = "Type is required." });
    }

    if (request.Price < 0 || request.Quantity < 0)
    {
        return Results.BadRequest(new { message = "Price and quantity must be zero or more." });
    }

    if (!await db.Users.AnyAsync(user => user.Id == request.RelatedUserId))
    {
        return Results.BadRequest(new { message = "Related pharmacist was not found." });
    }

    return null;
}
