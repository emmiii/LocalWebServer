using System.ComponentModel.DataAnnotations;

namespace LocalWebServer.Models;
public class Skill
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public string Description { get; set; }
}

