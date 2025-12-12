namespace autominus.Data;

public class Marke
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required DateTime LastModified { get; set; }
    public string? UserId { get; set; }
}