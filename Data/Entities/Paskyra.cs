namespace autominus.Data;

public class Paskyra
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    
    // Link to authentication user (nullable for existing data)
    public string? UserId { get; set; }
    
    // Paskyra must have 1 Telefonas, but Telefonas may or may not have Paskyra
    public required Telefonas Telefonas { get; set; }
}