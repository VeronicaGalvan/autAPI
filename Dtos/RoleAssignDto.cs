using System.ComponentModel.DataAnnotations;

namespace AuthAPI.Dtos
{
    public class RoleAssignDto
    {
        [Required]
        public string UserId { get; set; }

        [Required]
        public string RoleId { get; set; }
    }
}
