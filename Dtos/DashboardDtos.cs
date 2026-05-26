namespace PharmacyApi.Dtos;

public record DashboardSummaryResponse(
    int TotalItems,
    int Available,
    int LowStock,
    int OutOfStock,
    decimal InventoryValue,
    List<CategoryCountResponse> ByType);

public record CategoryCountResponse(string Type, int Count);
