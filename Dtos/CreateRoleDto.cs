using System.ComponentModel.DataAnnotations;

namespace AuthAPI.Dtos
{
    public class CreateRoleDto
    {
        [Required]
        public string RoleName { get; set; }
    }
}
