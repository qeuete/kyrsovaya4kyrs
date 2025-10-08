namespace Magaz.Models
{
    public class RegisterViewModel
    {
        public string Email { get; set; } = null!;
        public string Surname { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? MiddleName { get; set; }
        public string Password { get; set; } = null!;
        public string ConfirmPassword { get; set; } = null!;
    }

}
