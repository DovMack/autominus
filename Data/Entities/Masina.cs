using System.ComponentModel.DataAnnotations;
using Auth.Model;

namespace autominus.Data;

public class Masina
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required DateTime Created { get; set; }
    public required decimal Price { get; set; }
    
    public required Modelis Modeliai { get; set; }
    [Required]
    public required string UserId { get; set; }
    public required ForumRestUser User { get; set; }
}