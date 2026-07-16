using IEEE_Backend_Final_Project.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Session
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;
    public string? Abstract { get; set; }

    // الربط مع الايفنت
    public Guid? EventId { get; set; }
    [ForeignKey("EventId")]
    public virtual Events? Event { get; set; }

    // الربط مع السبيكر
    public Guid? SpeakerId { get; set; }
    [ForeignKey("SpeakerId")]
    public virtual Users? Speaker { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}