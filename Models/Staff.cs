using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace LocalWebServer.Models;
public class Staff
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    [NotNull]
    public bool Available { get; set; }
    [AllowNull]
    public Department Department { get; set; }
    public List<Skill> Skills { get; set; } = [];
}

