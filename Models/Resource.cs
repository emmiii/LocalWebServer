
using System.ComponentModel.DataAnnotations;

namespace LocalWebServer.Models;
public class Resource
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    [Required]
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

