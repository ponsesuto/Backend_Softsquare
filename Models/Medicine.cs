namespace PharmacyApi.Models;

public class Medicine
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string Status { get; set; }
    public required string Type { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int RelatedUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public User? Pharmacist { get; set; }
}
