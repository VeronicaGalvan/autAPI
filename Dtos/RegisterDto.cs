using System.ComponentModel.DataAnnotations;

namespace AuthAPI.Dtos
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public List<string>? Roles { get; set; }
    }
}
