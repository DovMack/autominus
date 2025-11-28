using System.ComponentModel.DataAnnotations;
using Auth.Model;

namespace autominus.Data;

public class Marke
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required DateTime LastModified { get; set; }
    [Required]
    public required string UserId { get; set; }
    public required ForumRestUser User { get; set; }
}