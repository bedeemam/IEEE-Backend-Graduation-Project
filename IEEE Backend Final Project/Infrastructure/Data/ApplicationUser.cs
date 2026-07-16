namespace IEEE_Backend_Final_Project.Infrastructure.Data
{
    using Microsoft.AspNetCore.Identity;

    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string University { get; set; }
    }
}