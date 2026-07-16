using IEEE_Backend_Final_Project.Domain.Entities;
using IEEE_Backend_Final_Project.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IEEE_Backend_Final_Project.Domain.Entities
{
    public class Notification
    {
    

            [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid UserId { get; set; } // FK المستلم

        [ForeignKey("UserId")]
        public Users User { get; set; } = null!;

        [Required, MaxLength(500)]
        public string Message { get; set; } = string.Empty; // محتوى الرسالة

        [Required]
        public NotificationType Type { get; set; } // نوع الإشعار (Enum)

        public bool IsRead { get; set; } = false; // هل قرأها اليوزر؟

        [Required]
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}