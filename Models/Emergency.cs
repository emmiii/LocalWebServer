using System.ComponentModel.DataAnnotations;

namespace LocalWebServer.Models;

public class Emergency
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Title { get; set; } = string.Empty;
    [Required]
    public string Description { get; set; } = string.Empty;
    public List<string> ActionsTaken { get; set; } = [];
    public DateTime StartTime { get; set; } = DateTime.Now;
}

