using System.ComponentModel.DataAnnotations;
using Template.Data;

namespace Template.DTOs
{
    // This class is Data Transfer Object - defines what data comes in or goes out of the API
    public class TenantDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [Phone]
        public string Phone { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public List<UserDto> Users { get; set; }
    }
}
