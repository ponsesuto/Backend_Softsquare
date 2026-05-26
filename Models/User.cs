namespace PharmacyApi.Models;

public class User
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public List<Medicine> Medicines { get; set; } = [];
}
