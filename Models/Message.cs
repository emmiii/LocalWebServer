using System.ComponentModel.DataAnnotations;
namespace LocalWebServer.Models;

public class Message
{
    [Key]
    public int? Id { get; set; }
    [Required]
    public string Title { get; set; } = string.Empty;
    [Required]
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    public Message(){}

    public Message(string title, string text) 
    {
        Title = title;
        Text = text;
    }

    public Message(int id, string title, string text) 
    {
        Id = id;
        Title = title;
        Text = text;
    }

    public Message(AddMessage msg)
    {
        Title = msg.Title;
        Text = msg.Text;
        CreatedAt = DateTime.Now;
    }
}

