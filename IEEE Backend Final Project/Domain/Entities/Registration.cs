using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IEEE_Backend_Final_Project.Domain.Entities
{
    public class Registration
    {
            [Key]
            public Guid Id { get; set; } = Guid.NewGuid(); 

            [Required]
            public Guid UserId { get; set; } // FK لجدول المستخدمين 

            [ForeignKey("UserId")]
            public Users User { get; set; } = null!;

            [Required]
            public Guid SessionId { get; set; } // FK لجدول السيشنز 

            [ForeignKey("SessionId")]
            public Session Session { get; set; } = null!;

            [Required]
            public DateTime RegisteredAt { get; set; } = DateTime.UtcNow; 

            public bool IsCancelled { get; set; } = false; // Soft Delete 
        }
    }                           

