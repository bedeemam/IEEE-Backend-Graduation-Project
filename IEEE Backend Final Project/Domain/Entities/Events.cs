using IEEE_Backend_Final_Project.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IEEE_Backend_Final_Project.Domain.Entities
{
    public class Events
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid? OrganizerId { get; set; }

        [ForeignKey("OrganizerId")]
        public virtual Users? Organizer { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Location is required")]
        public string Location { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public EventStatus Status { get; set; }

        // العلاقة مع السيشنز
        public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}