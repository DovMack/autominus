namespace autominus.Data;

public class Masina
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required DateTime Created { get; set; }
    public required decimal Price { get; set; }
    public string? Images { get; set; } // Comma-separated image filenames
    public string? UserId { get; set; }
    
    public required Modelis Modeliai { get; set; }
    
    // Many-to-many with Telefonas
    public ICollection<TelefonasMasina> TelefonasMasinos { get; set; } = new List<TelefonasMasina>();
}