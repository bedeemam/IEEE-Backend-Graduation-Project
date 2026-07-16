
using IEEE_Backend_Final_Project.Infrastructure.Data;

namespace IEEE_Backend_Final_Project.Domain.Entities
{
    public class RefreshToken
    {
        public Guid     Id        { get; set; }
        public string   Token     { get; set; } = string.Empty;
        public Guid     UserId    { get; set; }
        public ApplicationUser User      { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
        public bool     IsRevoked { get; set; } = false;
        public DateTime CreatedAt { get; set; }
    }
}

