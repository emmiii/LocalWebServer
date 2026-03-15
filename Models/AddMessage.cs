using System.ComponentModel.DataAnnotations;

namespace LocalWebServer.Models;
public class AddMessage
{
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
}

