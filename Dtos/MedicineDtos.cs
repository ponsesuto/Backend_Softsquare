using PharmacyApi.Models;

namespace PharmacyApi.Dtos;

public record MedicineRequest(
    string Name,
    string Description,
    string Status,
    string Type,
    decimal Price,
    int Quantity,
    int RelatedUserId);

public record MedicineResponse(
    int Id,
    string Name,
    string Description,
    string Status,
    string Type,
    decimal Price,
    int Quantity,
    int RelatedUserId,
    string PharmacistName,
    DateTime CreatedAt);

public static class MedicineMapping
{
    public static MedicineResponse ToResponse(this Medicine medicine) =>
        new(
            medicine.Id,
            medicine.Name,
            medicine.Description,
            medicine.Status,
            medicine.Type,
            medicine.Price,
            medicine.Quantity,
            medicine.RelatedUserId,
            medicine.Pharmacist?.FullName ?? "Unassigned",
            medicine.CreatedAt);
}
