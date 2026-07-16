using IEEE_Backend_Final_Project.Domain.Entities;
using IEEE_Backend_Final_Project.Infrastructure.Data;
using Microsoft.AspNetCore.Identity; // لازم دي
using Microsoft.AspNetCore.Mvc;

namespace IEEE_Backend_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // GET: api/users
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            // هنا بنادي على الـ Identity Users مباشرة
            var users = _userManager.Users.ToList();
            return Ok(users);
        }

        // GET: api/users/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(string id) 
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound("User not found!");

            return Ok(user);
        }
    }
}