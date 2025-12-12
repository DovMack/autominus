namespace autominus.Data;

public class Telefonas
{
    public int Id { get; set; }
    public required string PhoneNumber { get; set; }
    public string? UserId { get; set; }
    
    // 1 Telefonas to 0..1 Paskyra
    public Paskyra? Paskyra { get; set; }
    
    // Many-to-many with Masina
    public ICollection<TelefonasMasina> TelefonasMasinos { get; set; } = new List<TelefonasMasina>();
}