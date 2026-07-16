namespace IEEE_Backend_Final_Project.DTOs
{
    public class RegisterDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string University { get; set; }

        //     (IEEE_Secret_Admin_2026)    لاستقبال الرمز السري    bB
        public string? AdminSecretCode { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}