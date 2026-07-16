using IEEE_Backend_Final_Project.Domain.Enums;
using System.ComponentModel.DataAnnotations;
namespace IEEE_Backend_Final_Project.Domain.Entities
{
    public class Users
    {
        
            [Key]
            public Guid Id { get; set; } = Guid.NewGuid();


            [Required, MaxLength(100)]
            public string FullName { get; set; } = string.Empty; 
        


            [Required, EmailAddress]
            public string Email { get; set; } = string.Empty; 


            [Required]
            public string PasswordHash { get; set; } = string.Empty; 


            [Required]
            public UserRole Role { get; set; }

            [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
    }


